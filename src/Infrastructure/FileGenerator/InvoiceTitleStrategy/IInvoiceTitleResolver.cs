using ERP.Application.Invoices.Dto;

namespace ERP.Infrastructure.FileGenerator.InvoiceTitleStrategy;
public interface IInvoiceTitleResolver
{
    public string GetTitle(InvoiceGenerationDto entity);
}
