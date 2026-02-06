namespace ERP.Domain.Entities;
public class UserCompany : Company
{
    public string? Logo { get; set; }
    
    public string UserId { get; set; }
}