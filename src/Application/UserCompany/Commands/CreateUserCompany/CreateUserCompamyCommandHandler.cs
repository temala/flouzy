using ERP.Application.Common.Interfaces;
using ERP.Application.UserCompany.Dto;
using ERP.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.UserCompany.Commands.CreateUserCompany;

public class CreateUserCompamyCommandHandler : IRequestHandler<CreateUserCompanyCommand, UserCompanyDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _userService;

    public CreateUserCompamyCommandHandler(IApplicationDbContext context, ICurrentUserService userService)
    {
        _context = context;
        _userService = userService;
    }

    public async Task<UserCompanyDto> Handle(CreateUserCompanyCommand request, CancellationToken cancellationToken)
    {
        var entity = new Domain.Entities.UserCompany
        {
            Logo = request.Logo,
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
            UserId = _userService.UserId
        };

        _context.UserCompany.Add(entity);

        await _context.SaveChangesAsync(cancellationToken);

        entity.AddDomainEvent(new UserCompanyCreatedEvent(entity));

        var result = await _context.UserCompany.FirstAsync(i => i.Id == entity.Id);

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