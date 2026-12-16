namespace DMS.Application.Features.Aftercare;

public interface IAftercareAdminService
{
    Task<AftercarePageDto> SearchAsync(string? searchText, int page, int pageSize, CancellationToken ct = default);
    Task<AftercareInstructionDto?> GetAsync(int id, CancellationToken ct = default);
    Task<List<AftercareBodyPartDto>> BodyPartsAsync(CancellationToken ct = default);
    Task<AftercareInstructionDto> SaveAsync(AftercareInstructionDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}

public class AftercarePageDto
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public List<AftercareInstructionDto> Data { get; set; } = new();
}

public class AftercareInstructionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int RecordStatusId { get; set; } = 1;
    public List<AftercareBodyPartDto> BodyParts { get; set; } = new();
}

public class AftercareBodyPartDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}
