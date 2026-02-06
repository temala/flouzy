
using ERP.Application.Currency.Dto;
using ERP.Application.Currency.Queries.GetCurrencyListQuery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ERP.WebUI.Controllers;

[Authorize]
public class CurrenciesController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CurrencyListDto>> GetCurrenciesList([FromQuery] GetCurrencyListQuery query)
    {
        return await Mediator.Send(query);
    }
}