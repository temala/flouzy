using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.CraList.Queries.GetCraById;


public record GetCraByIdQuery : IRequest<Cra>
{
    public int Id { get; init; }
}

// ReSharper disable once UnusedType.Global