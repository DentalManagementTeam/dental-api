using System.Text;
using DMS.Application.Common.Interfaces;

namespace DMS.Infrastructure.Security;

public class SecureFileValidator : ISecureFileValidator
{
    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".webp", ".dcm", ".dicom", ".pdf", ".zip", ".tiff", ".tif", ".bmp"
    };

    private static readonly HashSet<string> DangerousExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".exe", ".bat", ".cmd", ".sh", ".ps1", ".vbs", ".js", ".dll", ".msi", ".com", ".scr", ".pif",
        ".php", ".asp", ".aspx", ".jsp", ".jspx", ".cgi", ".pl", ".py", ".pyw", ".jar", ".war", ".ear"
    };

    private const long MaxFileSizeBytes = 50 * 1024 * 1024; // 50 MB

    public (bool IsValid, string? ErrorMessage) ValidateFile(Stream stream, string fileName, string declaredContentType, long fileSizeBytes)
    {
        // 1. Check size limit
        if (fileSizeBytes <= 0)
        {
            return (false, "File payload is empty.");
        }

        if (fileSizeBytes > MaxFileSizeBytes)
        {
            return (false, $"File size ({fileSizeBytes / (1024 * 1024):N1} MB) exceeds maximum clinical archive limit of 50 MB.");
        }

        // 2. Directory traversal & dangerous path check
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return (false, "File name cannot be empty.");
        }

        if (fileName.Contains("..") || fileName.Contains('/') || fileName.Contains('\\') || fileName.Contains(':'))
        {
            return (false, "Security Alert: Path traversal sequence detected in file name.");
        }

        var ext = Path.GetExtension(fileName).ToLowerInvariant();

        // 3. Blacklist check
        if (DangerousExtensions.Contains(ext))
        {
            return (false, $"Security Alert: Execution of script or executable files ({ext}) is strictly prohibited.");
        }

        // 4. Whitelist check
        if (!AllowedExtensions.Contains(ext))
        {
            return (false, $"Unsupported file type '{ext}'. Allowed dental formats: JPEG, PNG, WEBP, DICOM (.dcm), PDF, ZIP, TIFF, BMP.");
        }

        // 5. Binary magic bytes signature check
        if (stream == null || !stream.CanRead)
        {
            return (false, "File stream cannot be read.");
        }

        var initialPos = stream.CanSeek ? stream.Position : 0;
        try
        {
            var header = new byte[16];
            var bytesRead = stream.Read(header, 0, header.Length);

            if (bytesRead < 4)
            {
                return (false, "File header is too short for signature verification.");
            }

            var isValidSignature = VerifyMagicBytes(header, ext, stream);
            if (!isValidSignature)
            {
                return (false, $"Security Alert: Binary header does not match expected signature for file type '{ext}'. File may be disguised malware.");
            }

            return (true, null);
        }
        finally
        {
            if (stream.CanSeek)
            {
                stream.Position = initialPos;
            }
        }
    }

    private static bool VerifyMagicBytes(byte[] header, string ext, Stream stream)
    {
        switch (ext)
        {
            case ".jpg":
            case ".jpeg":
                // JPEG: FF D8 FF
                return header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;

            case ".png":
                // PNG: 89 50 4E 47 0D 0A 1A 0A
                return header.Length >= 8 &&
                       header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47 &&
                       header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A;

            case ".pdf":
                // PDF: %PDF (25 50 44 46)
                return header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46;

            case ".bmp":
                // BMP: BM (42 4D)
                return header[0] == 0x42 && header[1] == 0x4D;

            case ".zip":
                // PK.. (50 4B 03 04)
                return header[0] == 0x50 && header[1] == 0x4B && header[2] == 0x03 && header[3] == 0x04;

            case ".tif":
            case ".tiff":
                // II*. (49 49 2A 00) or MM.* (4D 4D 00 2A)
                return (header[0] == 0x49 && header[1] == 0x49 && header[2] == 0x2A && header[3] == 0x00) ||
                       (header[0] == 0x4D && header[1] == 0x4D && header[2] == 0x00 && header[3] == 0x2A);

            case ".webp":
                // RIFF....WEBP
                if (header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46)
                {
                    if (header.Length >= 12)
                    {
                        var webpTag = Encoding.ASCII.GetString(header, 8, 4);
                        return webpTag == "WEBP";
                    }
                    return true;
                }
                return false;

            case ".dcm":
            case ".dicom":
                // Standard DICOM has 128 byte preamble followed by "DICM" (44 49 43 4D)
                if (stream.CanSeek && stream.Length >= 132)
                {
                    stream.Position = 128;
                    var dicmHeader = new byte[4];
                    var read = stream.Read(dicmHeader, 0, 4);
                    if (read == 4 && dicmHeader[0] == 0x44 && dicmHeader[1] == 0x49 && dicmHeader[2] == 0x43 && dicmHeader[3] == 0x4D)
                    {
                        return true;
                    }
                }
                // Pre-1993 or preamble-less DICOM begins with group 0008 or group 0002
                return (header[0] == 0x08 && header[1] == 0x00) || (header[0] == 0x02 && header[1] == 0x00) ||
                       (header[0] == 0x44 && header[1] == 0x49 && header[2] == 0x43 && header[3] == 0x4D);

            default:
                return false;
        }
    }
}
