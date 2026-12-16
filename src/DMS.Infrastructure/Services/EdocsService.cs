using DMS.Application.Common.Interfaces;
using DMS.Application.Features.Dental;
using DMS.Application.Features.Edocs;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMS.Infrastructure.Services;

public class EdocsService : IEdocsService
{
    private static readonly string[] SeedFolders = ["Postings - EOBs", "Private billing Docs", "temp", "Records"];

    private readonly ApplicationDbContext _db;
    private readonly ISecureFileValidator _files;
    private readonly IMalwareScanner _scanner;
    private readonly IDentalClinicService _clinic;
    private readonly string _root;

    public EdocsService(ApplicationDbContext db, ISecureFileValidator files, IMalwareScanner scanner, IDentalClinicService clinic)
    {
        _db = db;
        _files = files;
        _scanner = scanner;
        _clinic = clinic;
        _root = Path.Combine(AppContext.BaseDirectory, "App_Data", "edocs");
    }

    public async Task<EdocTreeDto> GetTreeAsync(CancellationToken ct = default)
    {
        await EnsureFoldersAsync(ct);
        var folders = await _db.Set<EdocFolder>().OrderBy(x => x.Name).ToListAsync(ct);
        var files = await _db.Set<EdocFile>().Where(x => !x.Indexed).ToListAsync(ct);
        return new EdocTreeDto
        {
            Folders = folders.Select(folder => new EdocFolderDto
            {
                Id = folder.Id,
                Name = folder.Name,
                ParentId = folder.ParentId,
                Files = files.Where(file => file.FolderId == folder.Id)
                    .OrderBy(file => file.OriginalName)
                    .Select(MapFile)
                    .ToList()
            }).ToList()
        };
    }

    public async Task<EdocFolderDto> CreateFolderAsync(string name, int? parentId, CancellationToken ct = default)
    {
        var clean = CleanName(name);
        if (parentId is int parent && !await _db.Set<EdocFolder>().AnyAsync(x => x.Id == parent, ct))
        {
            throw new InvalidOperationException("Choose a folder to put this one in.");
        }

        if (await _db.Set<EdocFolder>().AnyAsync(x => x.ParentId == parentId && x.Name == clean, ct))
        {
            throw new InvalidOperationException("A folder with that name already exists here.");
        }

        var row = new EdocFolder { Name = clean, ParentId = parentId };
        _db.Set<EdocFolder>().Add(row);
        await _db.SaveChangesAsync(ct);
        return new EdocFolderDto { Id = row.Id, Name = row.Name, ParentId = row.ParentId };
    }

    public async Task DeleteFolderAsync(int id, CancellationToken ct = default)
    {
        var folder = await _db.Set<EdocFolder>().FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException("Folder was not found.");
        if (await _db.Set<EdocFolder>().AnyAsync(x => x.ParentId == id, ct))
        {
            throw new InvalidOperationException("Remove the folders inside this one first.");
        }

        if (await _db.Set<EdocFile>().AnyAsync(x => x.FolderId == id && !x.Indexed, ct))
        {
            throw new InvalidOperationException("Remove the files in this folder first.");
        }

        folder.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<EdocUploadResultDto> UploadAsync(int folderId, IReadOnlyList<EdocUploadItem> files, CancellationToken ct = default)
    {
        if (!await _db.Set<EdocFolder>().AnyAsync(x => x.Id == folderId, ct))
        {
            throw new InvalidOperationException("Choose a folder before uploading.");
        }

        if (files.Count == 0)
        {
            throw new InvalidOperationException("Choose at least one file.");
        }

        Directory.CreateDirectory(_root);
        var result = new EdocUploadResultDto();
        var taken = await _db.Set<EdocFile>().Where(x => x.FolderId == folderId).Select(x => x.OriginalName).ToListAsync(ct);
        var used = new HashSet<string>(taken, StringComparer.OrdinalIgnoreCase);

        foreach (var file in files)
        {
            var display = Path.GetFileName(file.FileName);
            try
            {
                if (file.Content.CanSeek) file.Content.Position = 0;
                var check = _files.ValidateFile(file.Content, display, file.ContentType, file.Length);
                if (!check.IsValid)
                {
                    result.Errors.Add($"{display}: {check.ErrorMessage}");
                    continue;
                }

                if (file.Content.CanSeek) file.Content.Position = 0;
                var scan = await _scanner.ScanStreamAsync(file.Content, display, ct);
                if (!scan.IsClean)
                {
                    result.Errors.Add($"{display}: the file was rejected by the safety check.");
                    continue;
                }

                var stored = $"{Guid.NewGuid():N}{Path.GetExtension(display).ToLowerInvariant()}";
                var path = Path.Combine(_root, stored);
                if (file.Content.CanSeek) file.Content.Position = 0;
                await using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    await file.Content.CopyToAsync(output, ct);
                }

                var unique = NextName(display, used);
                used.Add(unique);
                var row = new EdocFile
                {
                    FolderId = folderId,
                    OriginalName = unique,
                    StoredName = stored,
                    ContentType = string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                    SizeBytes = new FileInfo(path).Length
                };
                _db.Set<EdocFile>().Add(row);
                await _db.SaveChangesAsync(ct);
                result.Files.Add(MapFile(row));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                result.Errors.Add($"{display}: the file could not be saved.");
            }
        }

        if (result.Files.Count == 0 && result.Errors.Count > 0)
        {
            throw new InvalidOperationException(string.Join(" ", result.Errors));
        }

        return result;
    }

    public async Task DeleteFileAsync(int id, CancellationToken ct = default)
    {
        var file = await _db.Set<EdocFile>().FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException("File was not found.");
        if (file.Indexed)
        {
            throw new InvalidOperationException("This file is already on the patient chart.");
        }

        var path = SafePath(file.StoredName);
        if (path != null && File.Exists(path))
        {
            File.Delete(path);
        }

        file.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
    }

    public async Task<EdocFileContent?> OpenAsync(int id, CancellationToken ct = default)
    {
        var file = await _db.Set<EdocFile>().FirstOrDefaultAsync(x => x.Id == id && !x.Indexed, ct);
        if (file == null) return null;
        var path = SafePath(file.StoredName);
        if (path == null || !File.Exists(path)) return null;
        var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        var type = file.OriginalName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? "application/pdf" : file.ContentType;
        return new EdocFileContent { Stream = stream, ContentType = type, Name = file.OriginalName };
    }

    public async Task<List<EdocVisitDto>> GetVisitsAsync(string patientId, CancellationToken ct = default)
    {
        var rows = await _db.Appointments
            .Where(x => x.PatientId == patientId && x.Status != "Blocked")
            .OrderByDescending(x => x.Date)
            .ThenByDescending(x => x.StartTime)
            .Take(100)
            .ToListAsync(ct);
        return rows.Select(x => new EdocVisitDto
        {
            Id = x.Key,
            Number = x.AppointmentNumber,
            Date = x.Date,
            StartTime = x.StartTime,
            Type = x.Type,
            Status = x.Status,
            DentistId = x.DentistId,
            DentistName = x.DentistName,
            CheckInNumber = x.CheckInNumber,
            IncidentNumber = x.IncidentNumber
        }).ToList();
    }

    public async Task<EdocIndexDto> IndexAsync(EdocIndexRequest request, string operatorName, string operatorRole, CancellationToken ct = default)
    {
        var file = await _db.Set<EdocFile>().FirstOrDefaultAsync(x => x.Id == request.FileId, ct)
            ?? throw new InvalidOperationException("Select a file to index.");
        if (file.Indexed)
        {
            throw new InvalidOperationException("This file is already indexed.");
        }

        var patient = await _db.Patients.FirstOrDefaultAsync(x => x.Key == request.PatientId, ct)
            ?? throw new InvalidOperationException("Select a patient.");
        var visit = await _db.Appointments.FirstOrDefaultAsync(x => x.Key == request.AppointmentId && x.PatientId == patient.Key, ct)
            ?? throw new InvalidOperationException("Select the visit this document belongs to.");
        var dentist = await _db.DentistProfiles.FirstOrDefaultAsync(x => x.Key == request.DentistId, ct)
            ?? throw new InvalidOperationException("Select a provider.");
        var title = await _db.Set<DocumentTitle>().FirstOrDefaultAsync(x => x.Id == request.DocumentTitleId && x.ActiveDocument, ct)
            ?? throw new InvalidOperationException("Select a document title.");
        if (!DateOnly.TryParse(request.DocDate, out _))
        {
            throw new InvalidOperationException("Enter the document date.");
        }

        var keywords = (request.Keywords ?? string.Empty).Trim();
        if (keywords.Length > 200)
        {
            throw new InvalidOperationException("Keywords can be 200 characters at most.");
        }

        var path = SafePath(file.StoredName) ?? throw new InvalidOperationException("The uploaded file is no longer available.");
        if (!File.Exists(path))
        {
            throw new InvalidOperationException("The uploaded file is no longer available.");
        }

        var tab = await _db.Set<DocumentTab>().FirstOrDefaultAsync(x => x.Id == title.DocumentTabId, ct);
        await using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        var chart = await _clinic.UploadDocumentFileAsync(stream, file.OriginalName, file.ContentType, new UploadDocumentRequestDto
        {
            PatientId = patient.Key,
            Title = title.Title,
            Category = string.IsNullOrWhiteSpace(tab?.Description) ? "E-Docs" : tab!.Description,
            CaptureDate = request.DocDate,
            Notes = string.IsNullOrWhiteSpace(keywords) ? visit.Type : $"{visit.Type}. {keywords}"
        }, operatorName, string.IsNullOrWhiteSpace(operatorRole) ? "Staff" : operatorRole, ct);

        var index = new EdocIndex
        {
            FileId = file.Id,
            PatientKey = patient.Key,
            PatientName = $"{patient.LastName}, {patient.FirstName}".Trim(' ', ','),
            AppointmentKey = visit.Key,
            VisitLabel = visit.Type,
            DentistKey = dentist.Key,
            DentistName = dentist.FullName,
            DocumentTitleId = title.Id,
            DocumentTitle = title.Title,
            DocDate = request.DocDate,
            Keywords = string.IsNullOrWhiteSpace(keywords) ? null : keywords,
            ClinicalDocumentKey = chart.Id
        };
        file.Indexed = true;
        _db.Set<EdocIndex>().Add(index);
        await _db.SaveChangesAsync(ct);
        TryDelete(path);
        return new EdocIndexDto
        {
            Id = index.Id,
            FileId = file.Id,
            PatientName = index.PatientName,
            DocumentTitle = index.DocumentTitle,
            ClinicalDocumentKey = index.ClinicalDocumentKey
        };
    }

    public async Task<List<EdocIndexedDto>> GetIndexedAsync(string patientId, CancellationToken ct = default)
    {
        var rows = await _db.Set<EdocIndex>().Where(x => x.PatientKey == patientId).OrderByDescending(x => x.DocDate).ToListAsync(ct);
        var visits = await _db.Appointments.Where(x => rows.Select(row => row.AppointmentKey).Contains(x.Key)).ToListAsync(ct);
        var branches = await _db.Branches.Where(x => visits.Select(visit => visit.BranchId).Contains(x.Key)).ToListAsync(ct);
        var files = await _db.Set<EdocFile>().Where(x => rows.Select(row => row.FileId).Contains(x.Id)).ToListAsync(ct);
        var titleIds = rows.Where(x => x.DocumentTitleId != null).Select(x => x.DocumentTitleId!.Value).Distinct().ToList();
        var titles = titleIds.Count == 0 ? [] : await _db.Set<DocumentTitle>().Where(x => titleIds.Contains(x.Id)).ToListAsync(ct);
        var tabIds = titles.Select(x => x.DocumentTabId).Distinct().ToList();
        var tabs = tabIds.Count == 0 ? [] : await _db.Set<DocumentTab>().Where(x => tabIds.Contains(x.Id)).ToListAsync(ct);
        return rows.Select(row =>
        {
            var visit = visits.FirstOrDefault(x => x.Key == row.AppointmentKey);
            var branch = branches.FirstOrDefault(x => x.Key == visit?.BranchId);
            var file = files.FirstOrDefault(x => x.Id == row.FileId);
            var title = titles.FirstOrDefault(x => x.Id == row.DocumentTitleId);
            var tab = tabs.FirstOrDefault(x => x.Id == title?.DocumentTabId);
            return new EdocIndexedDto
            {
                Id = row.Id,
                AppointmentId = row.AppointmentKey,
                VisitDate = string.IsNullOrWhiteSpace(visit?.Date) ? row.DocDate : visit.Date,
                VisitType = string.IsNullOrWhiteSpace(row.VisitLabel) ? visit?.Type ?? "" : row.VisitLabel,
                Location = branch?.Name ?? "",
                DocumentTitleId = row.DocumentTitleId,
                DocumentTitle = row.DocumentTitle,
                TabId = tab?.Id,
                TabName = tab?.Description ?? "",
                DentistId = row.DentistKey,
                ProviderName = row.DentistName ?? "",
                FileName = file?.OriginalName ?? row.DocumentTitle
            };
        }).ToList();
    }

    public async Task<EdocFileContent?> OpenIndexedAsync(int id, CancellationToken ct = default)
    {
        var index = await _db.Set<EdocIndex>().FirstOrDefaultAsync(x => x.Id == id, ct);
        if (index?.ClinicalDocumentKey == null) return null;
        var chart = await _db.Documents.FirstOrDefaultAsync(x => x.Key == index.ClinicalDocumentKey, ct);
        if (chart?.StoragePath == null || !File.Exists(chart.StoragePath)) return null;
        var name = string.IsNullOrWhiteSpace(chart.OriginalFileName) ? index.DocumentTitle : chart.OriginalFileName;
        var type = name.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ? "application/pdf" : chart.FileType ?? "application/octet-stream";
        return new EdocFileContent { Stream = new FileStream(chart.StoragePath, FileMode.Open, FileAccess.Read, FileShare.Read), ContentType = type, Name = name };
    }

    public async Task UnindexAsync(int id, CancellationToken ct = default)
    {
        var index = await _db.Set<EdocIndex>().FirstOrDefaultAsync(x => x.Id == id, ct)
            ?? throw new InvalidOperationException("Select a document to un-index.");
        var chart = await _db.Documents.FirstOrDefaultAsync(x => x.Key == index.ClinicalDocumentKey, ct)
            ?? throw new InvalidOperationException("The chart copy of this document was not found.");
        if (string.IsNullOrWhiteSpace(chart.StoragePath) || !File.Exists(chart.StoragePath))
        {
            throw new InvalidOperationException("The chart file is no longer available.");
        }

        var folder = await _db.Set<EdocFolder>().FirstOrDefaultAsync(x => x.ParentId == null && x.Name == "Un Index", ct);
        if (folder == null)
        {
            folder = new EdocFolder { Name = "Un Index" };
            _db.Set<EdocFolder>().Add(folder);
            await _db.SaveChangesAsync(ct);
        }

        Directory.CreateDirectory(_root);
        var ext = Path.GetExtension(string.IsNullOrWhiteSpace(chart.OriginalFileName) ? chart.StoragePath : chart.OriginalFileName);
        var stored = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
        var destination = Path.Combine(_root, stored);
        File.Copy(chart.StoragePath, destination, overwrite: false);

        var stamp = DateTime.Now.ToString("MMddyy-HHmmss");
        var display = $"{stamp} - {index.PatientName} - {index.DocumentTitle}{ext}";
        if (display.Length > 260) display = display[..250] + ext;
        var file = await _db.Set<EdocFile>().FirstOrDefaultAsync(x => x.Id == index.FileId, ct);
        if (file == null)
        {
            file = new EdocFile();
            _db.Set<EdocFile>().Add(file);
        }

        file.FolderId = folder.Id;
        file.OriginalName = display;
        file.StoredName = stored;
        file.ContentType = string.IsNullOrWhiteSpace(chart.FileType) ? "application/octet-stream" : chart.FileType;
        file.SizeBytes = new FileInfo(destination).Length;
        file.Indexed = false;
        chart.IsDeleted = true;
        index.IsDeleted = true;
        await _db.SaveChangesAsync(ct);
    }

    private async Task EnsureFoldersAsync(CancellationToken ct)
    {
        if (await _db.Set<EdocFolder>().AnyAsync(ct)) return;
        foreach (var name in SeedFolders)
        {
            _db.Set<EdocFolder>().Add(new EdocFolder { Name = name });
        }

        await _db.SaveChangesAsync(ct);
    }

    private string? SafePath(string storedName)
    {
        var name = Path.GetFileName(storedName);
        if (string.IsNullOrWhiteSpace(name) || name != storedName) return null;
        var path = Path.GetFullPath(Path.Combine(_root, name));
        var root = Path.GetFullPath(_root);
        return path.StartsWith(root, StringComparison.OrdinalIgnoreCase) ? path : null;
    }

    private static EdocFileDto MapFile(EdocFile file) => new()
    {
        Id = file.Id,
        FolderId = file.FolderId,
        Name = file.OriginalName,
        ContentType = file.ContentType,
        SizeBytes = file.SizeBytes
    };

    private static string CleanName(string name)
    {
        var clean = (name ?? string.Empty).Trim();
        if (clean.Length is 0 or > 80 || clean.Contains('/') || clean.Contains('\\') || clean.Contains(".."))
        {
            throw new InvalidOperationException("Enter a folder name of 80 characters or fewer.");
        }

        return clean;
    }

    private static string NextName(string fileName, HashSet<string> used)
    {
        var name = Path.GetFileName(fileName);
        if (!used.Contains(name)) return name;
        var stem = Path.GetFileNameWithoutExtension(name);
        var ext = Path.GetExtension(name);
        for (var i = 1; i < 1000; i++)
        {
            var candidate = $"{stem} ({i}){ext}";
            if (!used.Contains(candidate)) return candidate;
        }

        return $"{stem} ({Guid.NewGuid():N}){ext}";
    }

    private static void TryDelete(string path)
    {
        try { if (File.Exists(path)) File.Delete(path); } catch { }
    }
}
