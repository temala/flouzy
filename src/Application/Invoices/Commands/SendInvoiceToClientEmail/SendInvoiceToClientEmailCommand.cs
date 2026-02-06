using System.Collections.ObjectModel;
using ERP.Application.Invoices.Dto;
using MediatR;

namespace ERP.Application.Invoices.Commands.SendInvoiceToClientEmail;
public record SendInvoiceToClientEmailCommand : IRequest<InvoiceListItemDto>
{
    public required int InvoiceId { get; init; }
    public required string Message { get; init; }
    public required Collection<string> Emails { get; init; }
}
