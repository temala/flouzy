using ERP.Application.Currency.Dto;
using MediatR;

namespace ERP.Application.Currency.Queries.GetCurrencyListQuery;
public record GetCurrencyListQuery : IRequest<CurrencyListDto>
{
}
