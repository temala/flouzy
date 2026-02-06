using ERP.Application.Common.Mappings;

namespace ERP.Application.UserCompany.Dto;
public record UserCompanyDto : IMapFrom<Domain.Entities.UserCompany>
{
    public required int Id { get; init; }
    public string? Email { get; init; }

    public string? Telephone { get; init; }

    public string? CompanyName { get; init; }

    public string? Siret { get; init; }

    public string? Tva { get; init; }

    public string? Title { get; init; }

    public string? Address { get; init; }

    public string? PostalCode { get; init; }

    public string? Town { get; init; }

    public string? Country { get; init; }

    public string? Logo { get; init; }
}
