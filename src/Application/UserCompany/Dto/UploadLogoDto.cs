using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ERP.Application.Common.Mappings;

namespace ERP.Application.UserCompany.Dto;
public record UploadLogoDto 
{
    public required string Logo { get; init; }
}
