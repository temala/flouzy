using System.Security.Claims;
using ERP.Application.Authorization;
using Microsoft.AspNetCore.Mvc;
using ERP.Application.UserSettings.Dto;
using ERP.Application.UserSettings.Commands.CreateUserSettings;
using ERP.Application.UserSettings.Queries.GetUserSettings;
using Microsoft.AspNetCore.Authorization;

namespace ERP.WebUI.Controllers;

[Authorize]
public class UserSettingsController(SettingsOwnershipHandler settingsOwnershipHandler) : ApiControllerBase
{
    private readonly SettingsOwnershipHandler settingsOwnershipHandler = settingsOwnershipHandler;

    [HttpGet]
    public async Task<ActionResult<UserSettingsDto>> GetUserSettings()
    {
        var query = new GetUserSettingsQuery();
        query.UserId = settingsOwnershipHandler.GetUserId();
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<UserSettingsDto>> Create(CreateUserSettingsCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut]
    public async Task<ActionResult<UserSettingsDto>> Update(UpdateUserSettingsCommand command)
    {
        return await Mediator.Send(command);
    }
}