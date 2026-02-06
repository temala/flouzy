using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;

namespace ERP.Application.Common.Mappings;
public class ClientInvoiceListItemMapping
{
    public static ClientInvoiceListItemDto ToDto(Invoice invoice)
    {
        DateTime InvoiceDueDate = invoice.BillingDate.AddDays(invoice.DueDate);
        return new ClientInvoiceListItemDto
        {
            Id = invoice.Id,
            InvoiceNumber = invoice.Identifier,
            TotalTTC = invoice.InvoiceLines.Sum(line => line.Product.GetTotalTTC()) ?? 0,
            TotalHT = invoice.InvoiceLines.Sum(line => line.Product.PriceHT) ?? 0,
            Tax = invoice.InvoiceLines.Sum(line => line.Product.Tva) ?? 0,
            IssueDate = invoice.BillingDate,
            DueDate = InvoiceDueDate,
            DaysToPay = Math.Max(0, (InvoiceDueDate - DateTime.Now).Days),
            Status = invoice.Status,
            Currency = invoice.Currency,
        };
    }
}
