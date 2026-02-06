namespace ERP.Application.Currency.Dto;
public record CurrencyListDto
{
    public required IReadOnlyCollection<CurrencyDto> Currencies { get; init; }
}
