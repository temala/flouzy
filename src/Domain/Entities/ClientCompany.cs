namespace ERP.Domain.Entities;

public class ClientCompany : Company
{
    public string Name { get; set;}
    
    public string? ContactName { get; set; }
    
    public int? UserCompanyId { get; set; }
    
    public UserCompany? UserCompany { get; set; }
}