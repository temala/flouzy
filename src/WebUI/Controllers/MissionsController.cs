using ERP.Application.Authorization;
using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Missions.Commands.DeleteMission;
using ERP.Application.Missions.Commands.UpdateMission;
using ERP.Application.Missions.Queries.GetMissionsWithPagination;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection.Missions.Commands.CreateMission;
using Microsoft.Extensions.DependencyInjection.Missions.Queries.GetMissionById;

namespace ERP.WebUI.Controllers;

[Authorize]
public class MissionsController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<MissionListItemDto>>> GetMissionsWithPagination([FromQuery] GetMissionsWithPaginationQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpGet("GetMissionDetails")]
    public async Task<ActionResult<Mission>> GetMissionDetails([FromQuery] GetMissionByIdQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<MissionListItemDto>> Create(CreateMissionCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut]
    public async Task<ActionResult<Mission>> Update([FromQuery] int id, UpdateMissionCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }
        
        return await Mediator.Send(command);
    }


    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await Mediator.Send(new DeleteMissionCommand(id));
        }
        catch (Exception ex)
        {
            return BadRequest(new {message = ex.Message});
        }


        return NoContent();
    }
}