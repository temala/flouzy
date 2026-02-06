using ERP.Application.Invoices.Dto;

namespace ERP.Infrastructure.FileGenerator.InvoiceTitleStrategy;

public class EstimateTitleStrategy : IInvoiceTitleStrategy
{
    public string GetTitle(InvoiceGenerationDto entity)
    {
        return InvoiceResourse.Estimate;
    }
}