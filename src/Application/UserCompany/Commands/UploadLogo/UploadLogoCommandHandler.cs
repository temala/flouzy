using ERP.Application.Common.Interfaces;
using ERP.Application.UserCompany.Dto;
using MediatR;

namespace ERP.Application.UserCompany.Commands.UploadLogo;
public class UploadLogoCommandHandler : IRequestHandler<UploadLogoCommand, UploadLogoDto>
{
    private readonly IStorageService storageService;
    public UploadLogoCommandHandler(IStorageService storageService)
    {
        this.storageService = storageService;
    }
    public async Task<UploadLogoDto> Handle(UploadLogoCommand request, CancellationToken cancellationToken)
    {
        if (request.Photo.Length <= 0)
        {
            throw new Exception("Invalid photo upload request.");
        }
        var logoUrl = await storageService.UploadAsync($"{request.UserCompanyId}/{request.Photo.FileName}", request.Photo.OpenReadStream());

        return new UploadLogoDto() { Logo = logoUrl } ;
    }
}