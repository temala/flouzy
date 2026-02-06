using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Application.Invoices.Queries.PrintInvoiceById;
public record PreviewInvoiceByIdQuery : IRequest<FileStreamResult>
{
    public int Id { get; init; }
}
