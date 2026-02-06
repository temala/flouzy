using System.Globalization;
using AutoMapper;
using ERP.Application.Common.Interfaces;
using ERP.Application.UserSettings.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.UserSettings.Queries.GetUserSettings;

public class GetUserSettingsQueryHandler : IRequestHandler<GetUserSettingsQuery, UserSettingsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public GetUserSettingsQueryHandler(IApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<UserSettingsDto> Handle(GetUserSettingsQuery request, CancellationToken cancellationToken)
    {
        var entity = await _context.UserSettings.Include(setting => setting.Currency).FirstOrDefaultAsync(setting => setting.UserId == request.UserId, cancellationToken);
        var currency = entity?.Currency;
        if (currency == null)
        {
            var currencyCode = GetCurrencyCodeByLanguage();
            currency = (await _context.Currencies.FirstOrDefaultAsync(c => c.Code == currencyCode, cancellationToken))
                       ?? await _context.Currencies.FirstAsync(cancellationToken);
        }

        var company = await _context.UserCompany.SingleOrDefaultAsync(c => c.UserId == request.UserId, cancellationToken);

        return new UserSettingsDto() {Id = entity?.Id, PreferredLanguage = entity?.PreferredLanguage, Currency = currency, DefaultUserCompanyId = company.Id};
    }

    string GetCurrencyCodeByLanguage()
    {
        RegionInfo region = RegionInfo.CurrentRegion;
        return region.ISOCurrencySymbol;
    }
}