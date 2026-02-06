using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Application.Estimate.Queries.GenerateEstimateById;

public record GenerateEstimateByIdQuery : IRequest<FileStreamResult>
{
    public int Id { get; init; }
}
