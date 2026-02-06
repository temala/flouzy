using MediatR;

namespace ERP.Application.Invoices.Commands.DeleteInvoice;

public record DeleteInvoiceCommand(int Id) : IRequest;