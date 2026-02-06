using ERP.Application.Common.Models;

using ERP.Application.InvoiceIdPattern.Commands.CreateInvoiceIdPattern;
using ERP.Application.InvoiceIdPattern.Dto;
using ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternsWithPagination;
using ERP.Application.InvoiceIdPattern.Queries.GetInvoiceIdPatternTokens;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.WebUI.Controllers;

[Authorize]
public class MessageTemplateController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<MessageTemplateDto>>> GetMessageTemplatesWithPagination([FromQuery] GetMessageTemplatesWithPaginationQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("GetTokens")]
    public async Task<ActionResult<MessageTemplateTokensDto>> GetTokens([FromQuery] GetMessageTemplateTokensQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<MessageTemplateDto>> Create(CreateMessageTemplateCommand command)
    {
        return await Mediator.Send(command);
    }
}