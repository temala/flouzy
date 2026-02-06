using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Services;
public record AzureStorageSettings
{
    public required string ConnectionString { get; set; }
    public required string ContainerName { get; set; }
}
