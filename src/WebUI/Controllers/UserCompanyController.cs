using ERP.Application.Authorization;
using ERP.Application.UserCompany.Commands.CreateUserCompany;
using ERP.Application.UserCompany.Commands.UpdateUserCompany;
using ERP.Application.UserCompany.Commands.UploadLogo;
using ERP.Application.UserCompany.Dto;
using ERP.Application.UserCompany.Queries.GetUserCompany;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.WebUI.Controllers;

[Authorize]
public class UserCompanyController : ApiControllerBase
{
    [HttpPost]
    public async Task<ActionResult<UserCompanyDto>> Create(CreateUserCompanyCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpPost("UploadLogo")]
    public async Task<ActionResult<UploadLogoDto>> UploadLogo([FromForm] UploadLogoCommand command)
    {
        return await Mediator.Send(command);
    }

    [HttpGet]
    public async Task<ActionResult<UserCompanyDto?>> GetUserCompany([FromQuery] GetUserCompanyQuery query)
    {
        return await Mediator.Send(query);
    }

    [HttpPut]
    public async Task<ActionResult<UserCompanyDto>> Update([FromQuery] int id, UpdateUserCompanyCommand command)
    {
        if (id != command.Id)
        {
            return BadRequest();
        }
        
        return await Mediator.Send(command);
    }
}
