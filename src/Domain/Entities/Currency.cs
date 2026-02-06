namespace ERP.Domain.Entities;

public class Currency : BaseAuditableEntity
{
    public required string Name { get; set; }
    public required string Code { get; set; }
    public required string Symbol { get; set; }
}