using ERP.Domain.Entities;

namespace ERP.Application.Invoices.Dto;
public record ClientInvoiceListItemDto
{
    public required int Id { get; init; }
    public required string InvoiceNumber { get; init; }
    public required decimal TotalTTC { get; init; }
    public required decimal TotalHT { get; init; }
    public required decimal Tax { get; init; }
    public required DateTime IssueDate { get; init; }
    public required DateTime DueDate { get; init; }
    public required int DaysToPay { get; init; }
    public required InvoiceStatus Status { get; init; }
    public required Domain.Entities.Currency Currency { get; init; }

}
