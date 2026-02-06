using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.Clients.Commands.UpdateClient;

public class UpdateClientCommandHandler : IRequestHandler<UpdateClientCommand, ClientCompany>
{
    private readonly IApplicationDbContext _context;

    public UpdateClientCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ClientCompany> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.Clients
            .FindAsync([request.Id], cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException(nameof(ClientCompany), request.Id);
        }

        entity.Name = request.Name;
        entity.ContactName = request.ContactName;
        entity.Email = request.Email;
        entity.Telephone = request.Telephone;
        entity.CompanyName = request.CompanyName;
        entity.Siret = request.Siret;
        entity.Tva = request.Tva;
        entity.Title = request.Title;
        entity.Address = request.Address;
        entity.PostalCode = request.PostalCode;
        entity.Town = request.Town;
        entity.Country = request.Country;

        await _context.SaveChangesAsync(cancellationToken);

        return entity;
    }
}