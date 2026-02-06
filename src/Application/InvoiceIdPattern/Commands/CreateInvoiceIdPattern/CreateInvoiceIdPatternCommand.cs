using ERP.Application.InvoiceIdPattern.Dto;
using MediatR;

namespace ERP.Application.InvoiceIdPattern.Commands.CreateInvoiceIdPattern;
public class CreateInvoiceIdPatternCommand : IRequest<InvoiceIdPatternDto>
{
    public required string Label { get; init; }
    public required string Pattern { get; init; }
}
