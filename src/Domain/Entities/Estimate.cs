namespace ERP.Domain.Entities;

public class Estimate : InvoiceBase
{
    public Estimate()
    {
        this.InvoiceLines = new List<InvoiceLine>();
    }
}