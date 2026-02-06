using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Application.Invoices.Queries.PrintInvoiceById;
public record GenerateInvoicePdfByIdQuery : IRequest<FileStreamResult>
{
    public int Id { get; init; }
}
