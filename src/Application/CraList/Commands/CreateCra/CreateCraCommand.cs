using ERP.Domain.Entities;
using MediatR;
using Microsoft.Extensions.DependencyInjection.Cras.Queries.GetCrasWithPagination;

namespace ERP.Application.CraList.Commands.CreateCra;

public class CreateCraCommand: IRequest<CraListItemDto>
{
    public int Month { get; set; }
    
    public int Year { get; set; }
    
    public CraDay[] Days { get; set; }

    public int MissionId { get; set; }
    
    public Mission Mission { get; set; }
}