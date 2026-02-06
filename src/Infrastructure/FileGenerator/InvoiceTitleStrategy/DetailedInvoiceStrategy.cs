using ERP.Application.Invoices.Dto;

namespace ERP.Infrastructure.FileGenerator.InvoiceTitleStrategy;
public class DetailedInvoiceStrategy : IInvoiceTitleStrategy
{
    public string GetTitle(InvoiceGenerationDto entity)
    {
        return $"{InvoiceResourse.Invoice} - {entity.Identifier}";
    }
}