using ERP.Application.UserSettings.Dto;
using MediatR;

namespace ERP.Application.UserSettings.Commands.CreateUserSettings;
public record UpdateUserSettingsCommand : IRequest<UserSettingsDto>
{
    public int SettingId { get; init; }
    public string? PreferredLanguage { get; init; }
    public required int CurrencyId { get; init; }
}
