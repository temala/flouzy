using MediatR;

namespace ERP.Application.Estimate.Queries.GetEstimateById;
public record GetEstimateByIdQuery : IRequest<Domain.Entities.Estimate>
{
    public int Id { get; init; }
}