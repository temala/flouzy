namespace ERP.Domain.Entities;

public abstract class InvoiceBase : BaseAuditableEntity
{
    public int ClientId { get; set; }

    public ClientCompany Client { get; set; }

    public DateTime? PublishDate { get; set; }

    public string? Message { get; set; }

    public List<InvoiceLine> InvoiceLines { get; set; }

    public int UserCompanyId { get; set; }
    
    public UserCompany UserCompany { get; set; }

    public int CurrencyId { get; set; } = 1;
    
    public Currency Currency { get; set; }
}