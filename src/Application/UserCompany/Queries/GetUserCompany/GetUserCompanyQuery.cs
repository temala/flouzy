using ERP.Application.UserCompany.Dto;
using MediatR;

namespace ERP.Application.UserCompany.Queries.GetUserCompany;
public record GetUserCompanyQuery : IRequest<UserCompanyDto>
{
    public int Id { get; set; }
}
