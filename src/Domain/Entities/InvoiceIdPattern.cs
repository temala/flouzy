namespace ERP.Domain.Entities;

public class InvoiceIdPattern : BaseAuditableEntity
{
    public required string Label { get; set; }
    public required string Pattern { get; set; }
    public int Counter { get; set; }
    
    public string UserId { get; set; }
    
    public ApplicationUser User { get; set; }
}
