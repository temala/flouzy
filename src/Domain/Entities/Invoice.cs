namespace ERP.Domain.Entities;

public class Invoice: InvoiceBase
{
    public Invoice()
    {
        this.InvoiceLines = new List<InvoiceLine>();
        this.Status = InvoiceStatus.Draft;
    }
    
    public int IdentifierPatternId { get; set; }

    public InvoiceIdPattern IdentifierPattern { get; set; }

    public required string Identifier { get; set; }
    
    public InvoiceStatus Status { get; set; }

    public int DueDate { get; set; }

    public DateTime BillingDate { get; set; }
}

public enum InvoiceStatus
{
    Draft,
    Created,
    Sent,
    Paid,
    Late
}