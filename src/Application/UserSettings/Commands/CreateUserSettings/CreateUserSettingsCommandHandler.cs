using ERP.Application.Common.Interfaces;
using ERP.Application.UserSettings.Dto;
using ERP.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.UserSettings.Commands.CreateUserSettings;

public class CreateUserSettingsCommandHandler : IRequestHandler<CreateUserSettingsCommand, UserSettingsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _userService;

    public CreateUserSettingsCommandHandler(IApplicationDbContext context, ICurrentUserService userService)
    {
        _context = context;
        _userService = userService;
    }

    public async Task<UserSettingsDto> Handle(CreateUserSettingsCommand request, CancellationToken cancellationToken)
    {
        var entity = new Domain.Entities.UserSettings {PreferredLanguage = request.PreferredLanguage, CurrencyId = request.CurrencyId, UserId = _userService.UserId};

        entity.AddDomainEvent(new UserSettingsCreatedEvent(entity));

        _context.UserSettings.Add(entity);

        await _context.SaveChangesAsync(cancellationToken);

        var currency = await _context.Currencies.FindAsync(entity.CurrencyId);

        var company = await _context.UserCompany.FirstOrDefaultAsync(c => c.UserId == _userService.UserId);

        return new UserSettingsDto() {Id = entity.Id, PreferredLanguage = entity.PreferredLanguage, Currency = currency, DefaultUserCompanyId = company.Id};
    }
}