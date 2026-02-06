using ERP.Application.Invoices.Dto;
public interface IInvoiceTitleStrategy
{
    string GetTitle(InvoiceGenerationDto entity);
}
