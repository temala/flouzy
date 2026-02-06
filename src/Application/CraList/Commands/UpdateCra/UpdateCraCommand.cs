using ERP.Domain.Entities;
using MediatR;

namespace ERP.Application.CraList.Commands.UpdateCra;

public record UpdateCraCommand : IRequest<Cra>
{
    public int Id { get; set; }
    
    public int Month { get; set; }
    
    public int Year { get; set; }
    
    public CraDay[] days { get; set; }

    public int MissionId { get; set; }
}