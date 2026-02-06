using ERP.Application.InvoiceIdPattern.Commands.CreateInvoiceIdPattern;
using ERP.Application.InvoiceIdPattern.Dto;
using ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternsWithPagination;
using ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternTokens;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.WebUI.Controllers;

[Authorize]
public class InvoiceIdPatternsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<InvoiceIdPatternDto>>> GetPatternsWithPagination([FromQuery] GetInvoiceIdPatternsWithPaginationQuery query)
    {
        return (await Mediator.Send(query)).ToList();
    }

    [HttpGet("GetTokens")]
    public async Task<ActionResult<InvoiceIdPatternTokensDto>> GetTokens([FromQuery] GetInvoiceIdPatternTokensQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<InvoiceIdPatternDto>> Create(CreateInvoiceIdPatternCommand command)
    {
        return await Mediator.Send(command);
    }
}