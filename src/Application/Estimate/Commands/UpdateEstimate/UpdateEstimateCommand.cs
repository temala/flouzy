using ERP.Application.Estimate.Dto;
using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.Estimate.Commands.UpdateEstimate;
public record UpdateEstimateCommand : IRequest<EstimateListItemDto>
{
    public required int Id { get; set; }

    public required ClientCompany Client { get; set; }

    public string? Message { get; set; }

    public required UpdateInvoiceListItem[] InvoiceLines { get; set; }
}
