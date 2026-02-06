using ERP.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Application.Common.Interfaces;

public interface IPdfGenerator<in T>
{
    Task<FileStreamResult> GeneratePdf(T entity);
}