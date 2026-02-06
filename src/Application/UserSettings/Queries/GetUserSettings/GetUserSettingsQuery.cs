using ERP.Application.UserSettings.Dto;
using MediatR;

namespace ERP.Application.UserSettings.Queries.GetUserSettings;

public record GetUserSettingsQuery() : IRequest<UserSettingsDto>
{
    public string UserId { get; set; }
}
