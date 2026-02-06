using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.UserSettings.Commands.CreateUserSettings;
using ERP.Application.UserSettings.Dto;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Application.UserSettings.Commands.UpdateUserSettings;

public class UpdateUserSettingsCommandHandler : IRequestHandler<UpdateUserSettingsCommand, UserSettingsDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _userService;

    public UpdateUserSettingsCommandHandler(IApplicationDbContext context, ICurrentUserService userService)
    {
        _context = context;
        _userService = userService;
    }

    public async Task<UserSettingsDto> Handle(UpdateUserSettingsCommand request, CancellationToken cancellationToken)
    {
        var entity = await _context.UserSettings
            .FirstOrDefaultAsync(settings => settings.UserId == _userService.UserId, cancellationToken);

        if (entity == null)
        {
            throw new NotFoundException(nameof(ERP.Domain.Entities.UserSettings));
        }

        entity.PreferredLanguage = request.PreferredLanguage;
        entity.CurrencyId = request.CurrencyId;

        await _context.SaveChangesAsync(cancellationToken);

        var currency = await _context.Currencies.FindAsync(entity.CurrencyId);

        return new UserSettingsDto() {Id = entity.Id, PreferredLanguage = entity.PreferredLanguage, Currency = currency,};
    }
}