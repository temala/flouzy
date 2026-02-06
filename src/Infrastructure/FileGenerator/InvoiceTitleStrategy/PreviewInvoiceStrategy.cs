using ERP.Application.Invoices.Dto;

namespace ERP.Infrastructure.FileGenerator.InvoiceTitleStrategy;
public class PreviewInvoiceStrategy : IInvoiceTitleStrategy
{
    public string GetTitle(InvoiceGenerationDto entity)
    {
        return InvoiceResourse.InvoicePreview;
    }
}