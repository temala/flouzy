using ERP.Application.UserCompany.Dto;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace ERP.Application.UserCompany.Commands.UploadLogo;
public record UploadLogoCommand : IRequest<UploadLogoDto>
{
    public required IFormFile Photo { get; init; }
    public required int UserCompanyId { get; init; }
}