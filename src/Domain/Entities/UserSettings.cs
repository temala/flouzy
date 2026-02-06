using Microsoft.AspNetCore.Identity;

namespace ERP.Domain.Entities;

public class UserSettings : BaseAuditableEntity
{
    public string? PreferredLanguage { get; set; }
    public int CurrencyId { get; set; }
    public Currency Currency { get; set; }
    
    public string UserId { get; set; }
    
    public ApplicationUser User { get; set; } 
}