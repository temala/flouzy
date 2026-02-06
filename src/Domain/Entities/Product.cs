using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ERP.Domain.Entities;

public class Product : BaseAuditableEntity
{
    public string Name { get; set;}
    
    public decimal? Tva { get; set; }
    
    public decimal? PriceHT { get; set; }
    public int CurrencyId { get; set; }
    
    [ValidateNever()]
    public Currency Currency { get; set; }
    
    public string UserId { get; set; }
    
    [ValidateNever()]
    public ApplicationUser User { get; set; }
}