using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.UserCompany.Dto;
using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.UserCompany.Commands.UpdateUserCompany;

public class UpdateUserCompanyCommandHandler : IRequestHandler<UpdateUserCompanyCommand, UserCompanyDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateUserCompanyCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<UserCompanyDto> Handle(UpdateUserCompanyCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.UserCompany
            .FindAsync(new object[] { request.Id }, cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException(nameof(Mission), request.Id);
        }

        entity.Logo = request.Logo;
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

        return new UserCompanyDto()
        {
            Id = entity.Id,
            Logo = entity.Logo,
            Email = entity.Email,
            Telephone = entity.Telephone,
            CompanyName = entity.CompanyName,
            Siret = entity.Siret,
            Tva = entity.Tva,
            Title = entity.Title,
            Address = entity.Address,
            PostalCode = entity.PostalCode,
            Town = entity.Town,
            Country = entity.Country,
        };
    }
}