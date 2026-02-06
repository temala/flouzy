namespace ERP.Domain.Entities;

public static class InvoiceHelper
{
    public static decimal? GetTotalTTC(this Product product)
    {
        return product.PriceHT + (GetUnitVatAmount(product));
    }

    public static decimal? GetUnitVatAmount(this Product product)
    {
        return (product.Tva * product.PriceHT) / 100;
    }

    public static decimal? GetTotalTTC(this InvoiceLine l)
    {
        return  l.Product.GetTotalTTC() * l.Quantity;
    }

    public static decimal? GetTotalNet(this InvoiceLine l)
    {
        return l.Product.PriceHT * l.Quantity;
    }

    public static decimal? GetTotalVatAmount(this InvoiceLine l)
    {
        return l.Product.GetUnitVatAmount() * l.Quantity;
    }
    
    public static decimal? GetTotalTTC(this Invoice invoice)
    {
        return invoice.InvoiceLines.Sum(l => l.GetTotalTTC());
    }

    public static decimal? GetTotalNet(this Invoice invoice)
    {
        return invoice.InvoiceLines.Sum(l => l.GetTotalNet());
    }

    public static decimal? GetTotalVatAmount(this Invoice invoice)
    {
        return invoice.InvoiceLines.Sum(l => l.GetTotalVatAmount());
    }

    public static decimal? GetTotalVat(this Invoice invoice)
    {
        if (invoice.GetTotalNet() == 0) { return 0; }

        return invoice.GetTotalVatAmount()/invoice.GetTotalNet()*100;
    }
    
    public static decimal? GetTotalTTC(this Estimate invoice)
    {
        return invoice.InvoiceLines.Sum(l => l.GetTotalTTC());
    }

    public static decimal? GetTotalNet(this Estimate invoice)
    {
        return invoice.InvoiceLines.Sum(l => l.GetTotalNet());
    }

    public static decimal? GetTotalVatAmount(this Estimate invoice)
    {
        return invoice.InvoiceLines.Sum(l => l.GetTotalVatAmount());
    }

    public static decimal? GetTotalVat(this Estimate invoice)
    {
        if (invoice.GetTotalNet() == 0) { return 0; }

        return invoice.GetTotalVatAmount()/invoice.GetTotalNet()*100;
    }

    public static DateTime GetDueDate(this Invoice invoice)
    {
        return invoice.BillingDate.AddDays(invoice.DueDate);
    }
}