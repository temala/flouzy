using ERP.Application.Invoices.Dto;
using ERP.Domain.Entities;
using MediatR;

namespace Microsoft.Extensions.DependencyInjection.Invoices.Commands.CreateInvoice;

public class CreateInvoiceCommand: IRequest<InvoiceListItemDto>
{
    public ClientCompany Client { get; set; }
    
    public int DueDate { get; set; }
    
    public DateTime BillingDate { get; set; }
    
    public string? Message { get; set; }

    public InvoiceStatus Status { get; set; }
    public InvoiceLine[] InvoiceLines { get; set; }
    public int PatternId { get; set; }
    public Currency Currency { get; set; }
    
    public required int UserCompanyId { get; set; }
}