using ERP.Application.Authorization;
using Microsoft.AspNetCore.Authorization;
using ERP.Application.Common.Models;
using ERP.Application.Estimate.Commands.CreateEstimate;
using ERP.Application.Estimate.Commands.DeleteEstimate;
using ERP.Application.Estimate.Commands.SendEstimateToClientEmail;
using ERP.Application.Estimate.Commands.UpdateEstimate;
using ERP.Application.Estimate.Dto;
using ERP.Application.Estimate.Queries.GenerateEstimateById;
using ERP.Application.Estimate.Queries.GetEstimateById;
using ERP.Application.Estimate.Queries.GetEstimateWithPagination;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ERP.WebUI.Controllers;

[Authorize]
public class EstimatesController : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PaginatedList<EstimateListItemDto>>> GetEstimatesWithPagination([FromQuery] GetEstimateWithPaginationQuery query)
    {
        return await Mediator.Send(query);
    }
    
    [HttpGet("GetEstimateDetails")]
    public async Task<ActionResult<Estimate>> GetEstimateDetails([FromQuery] GetEstimateByIdQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost]
    public async Task<ActionResult<EstimateListItemDto>> Create(CreateEstimateCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPut]
    public async Task<ActionResult<EstimateListItemDto>> Update([FromQuery] int id, UpdateEstimateCommand command)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.SelectMany(x => x.Value.Errors.Select(p => p.ErrorMessage)).ToList();
            return BadRequest(errors);
        }
        if (id != command.Id )
        {
            return BadRequest();
        }
        
        return await Mediator.Send(command);
    }
    

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        await Mediator.Send(new DeleteEstimateCommand(id));

        return NoContent();
    }

    [HttpGet("GenerateEstimatePdf")]
    public async Task<FileStreamResult> GetEstimatePdf([FromQuery] GenerateEstimateByIdQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPost("SendEstimateToClientEmail")]
    public async Task<ActionResult<EstimateListItemDto>> SendEstimateToClientEmail(SendEstimateToClientEmailCommand command)
    {
        return await Mediator.Send(command);
    }
}