using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.Invoices.Commands.UpdateInvoice;

public record UpdateInvoiceCommand : IRequest<InvoiceListItemDto>
{
    public ClientCompany Client { get; set; }

    public int Id { get; set; }

    public string invoiceId { get; set; }

    public int DueDate { get; set; }

    public DateTime BillingDate { get; set; }

    public string Message { get; set; }

    public InvoiceStatus Status { get; set; }
    public UpdateInvoiceListItem[] InvoiceLines { get; set; }
    public Domain.Entities.Currency Currency { get; set; }
}
