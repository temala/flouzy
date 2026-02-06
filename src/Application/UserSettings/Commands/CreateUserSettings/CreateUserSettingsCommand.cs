using ERP.Application.UserSettings.Dto;
using MediatR;

namespace ERP.Application.UserSettings.Commands.CreateUserSettings;
public record CreateUserSettingsCommand : IRequest<UserSettingsDto>
{
    public string? PreferredLanguage { get; init; }
    public required int CurrencyId { get; init; }
}
