using ERP.Application.Common.PatternGenerator;

namespace ERP.Application.InvoiceIdPattern.Dto;
public record MessageTemplateTokensDto
{
    public required IReadOnlyCollection<Token> Tokens { get; init; }
}
