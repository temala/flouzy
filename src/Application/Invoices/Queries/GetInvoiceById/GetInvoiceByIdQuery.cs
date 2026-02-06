using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.Invoices.Queries.GetInvoiceById;

public record GetInvoiceByIdQuery : IRequest<Invoice>
{
    public int Id { get; init; }
}