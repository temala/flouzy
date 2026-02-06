using ERP.Application.Estimate.Dto;
using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.Estimate.Commands.CreateEstimate;

public class CreateEstimateCommand : IRequest<EstimateListItemDto>
{
    public required ClientCompany Client { get; set; }

    public string? Message { get; set; }

    public required InvoiceLine[] InvoiceLines { get; set; }
    
    public required int UserCompanyId { get; set; }
}
