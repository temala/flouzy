namespace ERP.Application.InvoiceIdPattern.Dto;
public record InvoiceIdPatternDto
{
    public required int Id { get; init; }
    public required string Label { get; init; }
    public required string Pattern { get; init; }
    public required string GeneratedPattern { get; init; }
}
