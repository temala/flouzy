using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Application.UserCompany.Dto;
using MediatR;

namespace ERP.Application.UserCompany.Commands.UpdateUserCompany;
public record UpdateUserCompanyCommand : IRequest<UserCompanyDto>
{
    public required int Id { get; init; }
    public string? Email { get; init; }

    public string? Telephone { get; init; }

    public required string CompanyName { get; init; }

    public string? Siret { get; init; }

    public string? Tva { get; init; }

    public string? Title { get; init; }

    public string? Address { get; init; }

    public string? PostalCode { get; init; }

    public string? Town { get; init; }

    public string? Country { get; init; }

    public string? Logo { get; init; }
}
