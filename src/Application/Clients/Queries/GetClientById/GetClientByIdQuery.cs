using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.Clients.Queries.GetClientById;


public record GetClientByIdQuery : IRequest<ClientCompany>
{
    public int Id { get; init; }
}