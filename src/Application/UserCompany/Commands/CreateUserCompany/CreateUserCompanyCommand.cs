using ERP.Application.UserCompany.Dto;
using MediatR;

namespace ERP.Application.UserCompany.Commands.CreateUserCompany;

public record CreateUserCompanyCommand : IRequest<UserCompanyDto>
{
    public int? Id { get; init; }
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
