using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.Invoices.Commands.UpdateInvoice;

public record UpdateInvoiceStatusCommand : IRequest<InvoiceListItemDto>
{
    public int Id { get; set; }
    
    public InvoiceStatus Status { get; set; }
}
