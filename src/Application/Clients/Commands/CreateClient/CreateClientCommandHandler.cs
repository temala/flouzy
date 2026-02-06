using ERP.Application.Clients.Queries.GetClientsWithPagination;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Entities;
using ERP.Domain.Events;
using MediatR;

namespace ERP.Application.Clients.Commands.CreateClient;

public class CreateClientCommandHandler : IRequestHandler<CreateClientCommand, ClientListItemDto>
{
    private readonly IApplicationDbContext _context;

    public CreateClientCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ClientListItemDto> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        var entity = new ClientCompany
        {
            Name = request.Name,
            ContactName = request.ContactName,
            Email = request.Email,
            Telephone = request.Telephone,
            CompanyName = request.CompanyName,
            Siret = request.Siret,
            Tva = request.Tva,
            Title = request.Title,
            Address = request.Address,
            PostalCode = request.PostalCode,
            Town = request.Town,
            Country = request.Country,
            UserCompanyId = request.UserCompanyId
        };

        entity.AddDomainEvent(new ClientCreatedEvent(entity));

        _context.Clients.Add(entity);

        await _context.SaveChangesAsync(cancellationToken);

        return new ClientListItemDto() {Id = entity.Id, Name = entity.Name};
    }
}