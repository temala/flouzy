using ERP.Application.Common.PatternGenerator;

namespace ERP.Application.InvoiceIdPattern.Dto;
public record InvoiceIdPatternTokensDto
{
    public required IReadOnlyCollection<Token> Tokens { get; init; }
}
