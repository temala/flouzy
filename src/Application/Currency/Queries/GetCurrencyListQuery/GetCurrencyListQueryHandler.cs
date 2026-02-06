using ERP.Application.Common.Interfaces;
using ERP.Application.Currency.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.Currency.Queries.GetCurrencyListQuery;
public class GetCurrencyListQueryHandler : IRequestHandler<GetCurrencyListQuery, CurrencyListDto>
{
    private readonly IApplicationDbContext context;

    public GetCurrencyListQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<CurrencyListDto> Handle(GetCurrencyListQuery request, CancellationToken cancellationToken)
    {
        var existingCurrencies = await context.Currencies.ToListAsync();

        var currencyDtos = existingCurrencies.Select(currency => new CurrencyDto
        {
            Id = currency.Id,
            Code = currency.Code,
            Name = currency.Name,
            Symbol = currency.Symbol,
        }).ToList();

        return new CurrencyListDto
        {
            Currencies = currencyDtos.AsReadOnly()
        };
    }
}
