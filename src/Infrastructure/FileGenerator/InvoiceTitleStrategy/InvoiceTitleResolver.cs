using ERP.Application.Invoices.Dto;

namespace ERP.Infrastructure.FileGenerator.InvoiceTitleStrategy;
public class InvoiceTitleResolver: IInvoiceTitleResolver
{
    public string GetTitle(InvoiceGenerationDto entity)
    {
        IInvoiceTitleStrategy invoiceStrategy;
        if (entity.IsInvoice) 
        {
            if (entity.IsPreview) 
            {
                invoiceStrategy = new PreviewInvoiceStrategy();
            }
            else
            {
                invoiceStrategy = new DetailedInvoiceStrategy();
            }
        }
        else
        {
            invoiceStrategy = new EstimateTitleStrategy();
        }

        return invoiceStrategy.GetTitle(entity);
    }
}
