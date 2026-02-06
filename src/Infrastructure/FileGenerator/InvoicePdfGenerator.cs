using ERP.Application.Common.Interfaces;
using ERP.Application.Invoices.Dto;
using ERP.Infrastructure.FileGenerator.InvoiceTitleStrategy;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Infrastructure.FileGenerator;

public class InvoicePdfGenerator : IPdfGenerator<InvoiceGenerationDto>
{
    private readonly IImageDownloader imageDownloader;
    private readonly IInvoiceTitleResolver invoiceTitleResolver;

    public InvoicePdfGenerator(IImageDownloader imageDownloader,IInvoiceTitleResolver invoiceTitleResolver)
    {
        this.imageDownloader = imageDownloader;
        this.invoiceTitleResolver = invoiceTitleResolver;
    }

    public async Task<FileStreamResult> GeneratePdf(InvoiceGenerationDto entity)
    {
        var builder = new InvoicePdfBuilder(entity);

        await builder.Open().AddLogo(imageDownloader);

        return builder
            .AddInvoiceDetails(invoiceTitleResolver)
            .AddUserDetails()
            .AddClientDetails()
            .AddMessage()
            .AddInvoiceLines()
            .AddTotal()
            .AddPaymentTerms()
            .AddCompanyDetails()
            .Close();
    }
}