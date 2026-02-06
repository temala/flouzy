using ERP.Domain.Entities;
using MediatR;

namespace Microsoft.Extensions.DependencyInjection.Missions.Queries.GetMissionById;

public record GetMissionByIdQuery : IRequest<Mission>
{
    public int Id { get; init; }
}

// ReSharper disable once UnusedType.Global