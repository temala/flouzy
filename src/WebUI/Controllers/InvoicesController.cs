using ERP.Application.Authorization;
using ERP.Application.Common.Models;
using ERP.Application.Invoices.Commands.DeleteInvoice;
using ERP.Application.Invoices.Commands.SendInvoiceToClientEmail;
using ERP.Application.Invoices.Commands.UpdateInvoice;
using ERP.Application.Invoices.Dto;
using ERP.Application.Invoices.Queries.GetInvoiceById;
using ERP.Application.Invoices.Queries.GetInvoicesWithPagination;
using ERP.Application.Invoices.Queries.PrintInvoiceById;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection.Invoices.Commands.CreateInvoice;


namespace ERP.WebUI.Controllers;

[Authorize]
public class InvoicesController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<InvoiceListItemDto>>> GetInvoicesWithPagination([FromQuery] GetInvoicesWithPaginationQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("GetInvoiceDetails")]
    public async Task<ActionResult<Invoice>> GetInvoiceDetails([FromQuery] GetInvoiceByIdQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<InvoiceListItemDto>> Create(CreateInvoiceCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut]
    public async Task<ActionResult<InvoiceListItemDto>> Update([FromQuery] int id, UpdateInvoiceCommand command)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.SelectMany(x => x.Value.Errors.Select(p => p.ErrorMessage)).ToList();
            return BadRequest(errors);
        }

        if (id != command.Id)
        {
            return BadRequest();
        }

        return await Mediator.Send(command);
    }

    [HttpPut("UpdateStatus")]
    public async Task<ActionResult<InvoiceListItemDto>> UpdateStatus([FromQuery] int id, UpdateInvoiceStatusCommand command)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.SelectMany(x => x.Value.Errors.Select(p => p.ErrorMessage)).ToList();
            return BadRequest(errors);
        }

        if (id != command.Id)
        {
            return BadRequest();
        }

        return await Mediator.Send(command);
    }


    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await Mediator.Send(new DeleteInvoiceCommand(id));

        return NoContent();
    }

    [HttpGet("GenerateInvoicePdf")]
    public async Task<FileStreamResult> GetInvoicePdf([FromQuery] GenerateInvoicePdfByIdQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("PreviewInvoice")]
    public async Task<FileStreamResult> GetInvoicePreview([FromQuery] PreviewInvoiceByIdQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost("SendInvoiceToClientEmail")]
    public async Task<ActionResult<InvoiceListItemDto>> SendInvoiceToClientEmail(SendInvoiceToClientEmailCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPost("SendInvoiceReminder")]
    public async Task<ActionResult<InvoiceListItemDto>> SendInvoiceReminder(SendInvoiceReminderCommand command)
    {
        return await Mediator.Send(command);
    }
}