using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Common.Interfaces;

public interface IImageDownloader
{
    Task<byte[]> DownloadImageAsync(string imageUrl);
}

