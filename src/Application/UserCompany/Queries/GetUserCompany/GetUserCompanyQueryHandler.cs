using AutoMapper;
using ERP.Application.Common.Interfaces;
using ERP.Application.UserCompany.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.UserCompany.Queries.GetUserCompany;

public class GetUserCompanyQueryHandler : IRequestHandler<GetUserCompanyQuery, UserCompanyDto?>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetUserCompanyQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserCompanyDto?> Handle(GetUserCompanyQuery request, CancellationToken cancellationToken)
    {
        var entity = await _context.UserCompany.FirstOrDefaultAsync(company => company.Id == request.Id, cancellationToken);

        if (entity == null) { return null; }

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