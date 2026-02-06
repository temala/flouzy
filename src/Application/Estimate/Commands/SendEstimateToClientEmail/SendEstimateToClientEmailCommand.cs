using ERP.Application.Estimate.Dto;
using MediatR;

namespace ERP.Application.Estimate.Commands.SendEstimateToClientEmail;
public record SendEstimateToClientEmailCommand : IRequest<EstimateListItemDto>
{
    public required int Id { get; init; }
}
