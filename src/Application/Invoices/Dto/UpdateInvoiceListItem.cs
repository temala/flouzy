using ERP.Domain.Entities;

namespace ERP.Application.Invoices.Dto;

public record UpdateInvoiceListItem
{
    public int Id { get; set; }
    public Product Product { get; set; }

    public int ProductId { get; set; }

    public DateTime Date { get; set; }

    public int Quantity { get; set; }
}