using Microsoft.AspNetCore.Identity;

namespace ERP.Domain.Entities;
public class MessageTemplate: BaseAuditableEntity
{
    public required string Label { get; set; }
    public required string Pattern { get; set; }
    
    public string UserId { get; set; }
    public ApplicationUser User { get; set; }
}
