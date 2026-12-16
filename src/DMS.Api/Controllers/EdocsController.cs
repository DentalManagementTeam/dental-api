using DMS.Application.Common.Models;
using DMS.Application.Features.Edocs;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/edocs")]
public class EdocsController : ApiControllerBase
{
    private readonly IEdocsService _edocs;

    public EdocsController(IEdocsService edocs)
    {
        _edocs = edocs;
    }

    [HttpGet("tree")]
    public async Task<ActionResult<ApiResponse<EdocTreeDto>>> Tree(CancellationToken ct)
        => await Run(() => _edocs.GetTreeAsync(ct));

    [HttpPost("folders")]
    public async Task<ActionResult<ApiResponse<EdocFolderDto>>> CreateFolder([FromBody] EdocFolderRequest request, CancellationToken ct)
        => await Run(() => _edocs.CreateFolderAsync(request.Name, request.ParentId, ct));

    [HttpDelete("folders/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteFolder(int id, CancellationToken ct)
        => await Run(async () => { await _edocs.DeleteFolderAsync(id, ct); return true; });

    [HttpPost("files")]
    [RequestSizeLimit(52_428_800)]
    [RequestFormLimits(MultipartBodyLengthLimit = 52_428_800)]
    public async Task<ActionResult<ApiResponse<EdocUploadResultDto>>> Upload([FromForm] int folderId, [FromForm] List<IFormFile> files, CancellationToken ct)
    {
        var items = new List<EdocUploadItem>();
        foreach (var file in files)
        {
            items.Add(new EdocUploadItem(file.FileName, file.ContentType, file.Length, file.OpenReadStream()));
        }

        try
        {
            return await Run(() => _edocs.UploadAsync(folderId, items, ct));
        }
        finally
        {
            foreach (var item in items) await item.Content.DisposeAsync();
        }
    }

    [HttpDelete("files/{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteFile(int id, CancellationToken ct)
        => await Run(async () => { await _edocs.DeleteFileAsync(id, ct); return true; });

    [HttpGet("files/{id:int}/content")]
    public async Task<IActionResult> Content(int id, CancellationToken ct)
    {
        var file = await _edocs.OpenAsync(id, ct);
        if (file == null) return NotFound();
        return File(file.Stream, file.ContentType);
    }

    [HttpGet("visits")]
    public async Task<ActionResult<ApiResponse<List<EdocVisitDto>>>> Visits([FromQuery] string patientId, CancellationToken ct)
        => await Run(() => _edocs.GetVisitsAsync(patientId, ct));

    [HttpPost("index")]
    public async Task<ActionResult<ApiResponse<EdocIndexDto>>> Index([FromBody] EdocIndexRequest request, CancellationToken ct)
        => await Run(() => _edocs.IndexAsync(request, GetOperatorName(), GetAuthenticatedRole(), ct));

    [HttpGet("indexed")]
    public async Task<ActionResult<ApiResponse<List<EdocIndexedDto>>>> Indexed([FromQuery] string patientId, CancellationToken ct)
        => await Run(() => _edocs.GetIndexedAsync(patientId, ct));

    [HttpGet("indexed/{id:int}/content")]
    public async Task<IActionResult> IndexedContent(int id, CancellationToken ct)
    {
        var file = await _edocs.OpenIndexedAsync(id, ct);
        if (file == null) return NotFound();
        return File(file.Stream, file.ContentType);
    }

    [HttpPut("unindex")]
    public async Task<ActionResult<ApiResponse<bool>>> Unindex([FromBody] EdocUnindexRequest request, CancellationToken ct)
        => await Run(async () => { await _edocs.UnindexAsync(request.Id, ct); return true; });

    private async Task<ActionResult<ApiResponse<T>>> Run<T>(Func<Task<T>> action)
    {
        try
        {
            return Success(await action());
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<T>(ex.Message);
        }
    }
}

public class EdocFolderRequest
{
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
}

public class EdocUnindexRequest
{
    public int Id { get; set; }
}
