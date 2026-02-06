using ERP.Application.Common.Interfaces;
using ERP.Domain.Entities;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Microsoft.AspNetCore.Mvc;
using System.Net.Mime;
using iTextSharp.text.pdf.draw;
using ERP.Application.Invoices.Dto;
using ERP.Infrastructure.FileGenerator.InvoiceTitleStrategy;

namespace ERP.Infrastructure.FileGenerator;

public class InvoicePdfBuilder
{
    private readonly Document document = new(PageSize.A4, 42.5f, 42.5f, 34, 51);
    private Font headerFont;
    private Font subHeaderFont;
    private Font textFont;
    private readonly BaseColor primaryColor = new(51, 51, 51);
    private readonly BaseColor secondaryColor = new(221, 221, 221);
    private readonly PdfPTable detailsTable = new(3) {WidthPercentage = 100, SpacingBefore = 10, SpacingAfter = 10};
    private Stream stream;
    private PdfWriter pdfWriter;
    private readonly InvoiceGenerationDto entity;

    public InvoicePdfBuilder(InvoiceGenerationDto entity)
    {
        this.entity = entity;
    }

    public InvoicePdfBuilder Open()
    {
        InitDocumentStyle();
        stream = new MemoryStream();
        pdfWriter = PdfWriter.GetInstance(document, stream);
        // pdfWriter.SetFullCompression();
        document.Open();
        return this;
    }

    public async Task AddLogo(IImageDownloader imageDownloader)
    {
        var imageCell = new PdfPCell {Border = Rectangle.NO_BORDER, PaddingRight = 5, HorizontalAlignment = Element.ALIGN_LEFT};
        if (!string.IsNullOrEmpty(entity?.UserCompany?.Logo))
        {
            byte[] imageData = await imageDownloader.DownloadImageAsync(entity.UserCompany.Logo);
            var image = Image.GetInstance(imageData);
            image.ScaleToFit(96, 96);
            imageCell.AddElement(image);
        }

        detailsTable.AddCell(imageCell);
        detailsTable.AddCell(new PdfPCell() {Border = Rectangle.NO_BORDER,});
    }

    public Paragraph AddInvoiceDetailsTitle(IInvoiceTitleResolver titleResolver)
    {
        var invoiceDetailsTitle = new Paragraph { Alignment = Element.ALIGN_RIGHT, SpacingAfter = 6 };
        invoiceDetailsTitle.Add(new Phrase(titleResolver.GetTitle(entity), headerFont));
        return invoiceDetailsTitle;
    }

    public Paragraph AddInvoiceDetailsBody()
    {
        var invoiceDetails = new Paragraph { Alignment = Element.ALIGN_RIGHT, Font = null, };
        if (entity.BillingDate != null)
        {
            invoiceDetails.Add(new Phrase($"{InvoiceResourse.InvoiceDate}: {entity.BillingDate:dd.MM.yyyy}", textFont));
            invoiceDetails.Add(Chunk.NEWLINE);

            if (entity.DueDate != null)
            {
                DateTime invoiceDueDate = entity.BillingDate.Value.AddDays(entity.DueDate.Value);
                invoiceDetails.Add(new Phrase($"{InvoiceResourse.DueDate}: {invoiceDueDate:dd.MM.yyyy}", textFont));
            }
        }
        return invoiceDetails;
    }
    public InvoicePdfBuilder AddInvoiceDetails(IInvoiceTitleResolver titleResolver)
    {
        PdfPCell detailsCell = new PdfPCell() { PaddingLeft = 5, Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT };
        detailsCell.AddElement(AddInvoiceDetailsTitle(titleResolver));
        detailsCell.AddElement(AddInvoiceDetailsBody());
        detailsTable.AddCell(detailsCell);
        return this;
    }

    public InvoicePdfBuilder AddUserDetails()
    {
        var cell = new PdfPCell() { PaddingTop = 10, PaddingRight = 5, Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_RIGHT};
        if (entity?.UserCompany != null)
        {
            var userInfo = new Paragraph();
            var phrases = 
                new Phrase[]
                {
                    new Phrase($"{entity.UserCompany.CompanyName}", subHeaderFont),
                    new Phrase($"{entity.UserCompany.Title}", subHeaderFont),
                    new Phrase($"{entity.UserCompany.Address}", textFont),
                    new Phrase($"{entity.UserCompany.PostalCode} {entity.UserCompany.Town}", textFont),
                    new Phrase($"{entity.UserCompany.Telephone}", textFont),
                    new Phrase($"{entity.UserCompany.Email}", textFont),
                };
            userInfo.AddAll(phrases.Select(phrase => new Paragraph(phrase) { SpacingAfter = 1, SpacingBefore = 1 }).ToList());
            cell.AddElement(userInfo);
        }

        detailsTable.AddCell(cell);
        detailsTable.AddCell(new PdfPCell() {Border = Rectangle.NO_BORDER,});
        return this;
    }

    public InvoicePdfBuilder AddClientDetails()
    {
        var clientInfo = new Paragraph();
        var phrases = 
            new Phrase[]
            {
                new ($"{entity.Client.CompanyName}", subHeaderFont),
                new ($"{entity.Client.ContactName}", subHeaderFont),
                new ($"{entity.Client.Address}", textFont),
                new ($"{entity.Client.PostalCode} {entity.Client.Town}", textFont),
                new ($"{entity.Client.Telephone}", textFont),
                new ($"{entity.Client.Email}", textFont),
            };
        clientInfo.AddAll(phrases.Select(phrase => new Paragraph(phrase) { SpacingAfter = 1, SpacingBefore = 1 }).ToList());
        var cell = new PdfPCell() {PaddingTop = 10, Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_LEFT};
        cell.AddElement(clientInfo);
        detailsTable.AddCell(cell);
        document.Add(detailsTable);
        return this;
    }

    public InvoicePdfBuilder AddMessage()
    {
        if (!string.IsNullOrEmpty(entity?.Message))
        {
            var messageParagraph = new Paragraph(entity.Message, textFont) {SpacingAfter = 10};
            document.Add(messageParagraph);
        }

        return this;
    }

    public InvoicePdfBuilder AddInvoiceLines()
    {
        var table = new PdfPTable(6) {WidthPercentage = 100, SpacingBefore = 10};
        table.SetWidths(new float[] {2, 1, 1, 1, 1, 1});

        AddCellToHeader(table, InvoiceResourse.Description, subHeaderFont, Element.ALIGN_LEFT);
        AddCellToHeader(table, InvoiceResourse.Date, subHeaderFont);
        AddCellToHeader(table, InvoiceResourse.Qty, subHeaderFont);
        AddCellToHeader(table, InvoiceResourse.UnitPrice, subHeaderFont);
        AddCellToHeader(table, InvoiceResourse.Vat, subHeaderFont);
        AddCellToHeader(table, InvoiceResourse.Total, subHeaderFont);

        foreach (var line in entity.InvoiceLines)
        {
            AddCellToBody(table, line.Product.Name, textFont, Element.ALIGN_LEFT);
            AddCellToBody(table, line.Date.ToString("dd.MM.yyyy"), textFont);
            AddCellToBody(table, line.Quantity.ToString(), textFont);
            AddCellToBody(table, $"{entity.Currency.Symbol}{line.Product.PriceHT:F2}", textFont);
            AddCellToBody(table, $"%{line.Product.Tva:F2}", textFont);
            AddCellToBody(table, $"{entity.Currency.Symbol}{line.GetTotalTTC():F2}", textFont);
        }

        document.Add(table);

        var divider = new Paragraph(new Chunk(new LineSeparator(1f, 100f, primaryColor, Element.ALIGN_CENTER, 10)));
        document.Add(divider);
        return this;
    }

    public InvoicePdfBuilder AddTotal()
    {
        var totalsTable = new PdfPTable(2)
        {
            HorizontalAlignment = Element.ALIGN_RIGHT,
            LockedWidth = true,
            TotalWidth = 141.7f,
            SpacingBefore = 10,
            SpacingAfter = 10
        };
        totalsTable.SetWidths(new float[] {2, 1});

        AddTotalRow($"{InvoiceResourse.TotalExclVat}:", $"{entity.Currency.Symbol}{entity.TotalTTCExclVat:F2}");
        AddTotalRow($"{InvoiceResourse.Vat} {entity.TotalVat:F2}% :", $"{entity.Currency.Symbol}{entity.TotalVatAmount:F2}");
        AddTotalRow($"{InvoiceResourse.TotalAmountDue}:", $"{entity.Currency.Symbol}{entity.TotalTTC:F2}", true);
        document.Add(totalsTable);
        return this;

        void AddTotalRow(string title, string value, bool isTotal = false)
        {
            var border = isTotal ? Rectangle.TOP_BORDER : Rectangle.NO_BORDER;
            var paddingTop = isTotal ? 5 : 0;
            var font = new Font(subHeaderFont);
            font.Size = isTotal ? 9.75f : 7.5f;
            var titleCell = new PdfPCell(new Phrase(title, font))
            {
                Border = border,
                BorderColor = primaryColor,
                BorderWidth = 1,
                PaddingBottom = 5,
                PaddingTop = paddingTop,
                HorizontalAlignment = Element.ALIGN_LEFT
            };
            var valueCell = new PdfPCell(new Phrase(value, font))
            {
                Border = border,
                BorderColor = primaryColor,
                BorderWidth = 1,
                PaddingBottom = 5,
                PaddingTop = paddingTop,
                HorizontalAlignment = Element.ALIGN_RIGHT
            };
            totalsTable.AddCell(titleCell);
            totalsTable.AddCell(valueCell);
        }
    }

    public InvoicePdfBuilder AddPaymentTerms()
    {
        if (entity.DueDate.HasValue)
        {
            var termsParagraph = new Paragraph($"{InvoiceResourse.PaymentTerms}: {entity.DueDate} {InvoiceResourse.Days}", subHeaderFont) { SpacingBefore = 10 };
            document.Add(termsParagraph);
        }
        return this;
    }

    public InvoicePdfBuilder AddCompanyDetails()
    {
        if (entity?.UserCompany != null)
        {
            Paragraph bottomParagraph = new Paragraph() { Alignment = Element.ALIGN_CENTER };
            var phrases = new Phrase[]
            {
            new Phrase($"{entity.UserCompany.CompanyName}", textFont),
            new Phrase(Chunk.NEWLINE),
            new Phrase($"{entity.UserCompany.Address}, {entity.UserCompany.PostalCode} {entity.UserCompany.Town!.ToUpper()}", textFont),
            new Phrase(Chunk.NEWLINE),
            new Phrase($"{InvoiceResourse.SiretNumber}: {entity.UserCompany.Siret} - {InvoiceResourse.VatNumber}: {entity.UserCompany.Tva}", textFont)
            };
            bottomParagraph.AddAll(phrases.Select(phrase => new Paragraph(phrase) { SpacingAfter = 1, SpacingBefore = 1 }).ToList());
            var table = new PdfPTable(1) { TotalWidth = document.PageSize.Width - document.LeftMargin - document.RightMargin, HorizontalAlignment = Element.ALIGN_CENTER };
            var cell = new PdfPCell(bottomParagraph) { Border = Rectangle.NO_BORDER, HorizontalAlignment = Element.ALIGN_CENTER, VerticalAlignment = Element.ALIGN_MIDDLE };
            table.AddCell(cell);
            table.WriteSelectedRows(0, -1, document.LeftMargin, document.BottomMargin, pdfWriter.DirectContent);
        }

        return this;
    }


    public FileStreamResult Close()
    {
        pdfWriter.CloseStream = false;
        document.Close();
        stream.Position = 0;
        return new FileStreamResult(stream, MediaTypeNames.Application.Pdf)
        {
            FileDownloadName = entity.IsInvoice ? $"{InvoiceResourse.Invoice}-{entity.Identifier}.pdf" : $"{InvoiceResourse.Estimate}.pdf"
        };
    }

    private void InitDocumentStyle()
    {
        headerFont = FontFactory.GetFont(FontFactory.HELVETICA, 15.75f, Font.BOLD, primaryColor);
        subHeaderFont = FontFactory.GetFont(FontFactory.HELVETICA, 9, Font.BOLD, primaryColor);
        textFont = FontFactory.GetFont(FontFactory.HELVETICA, 9, Font.NORMAL, primaryColor);
        detailsTable.SetWidths(new float[] {75, 25, 80});
    }

    private void AddCellToHeader(PdfPTable table, string text, Font font, int align = Element.ALIGN_CENTER)
    {
        var cell = new PdfPCell(new Phrase(text, font)) {HorizontalAlignment = align, Padding = 5, BackgroundColor = secondaryColor, Border = Rectangle.NO_BORDER};
        table.AddCell(cell);
    }

    private void AddCellToBody(PdfPTable table, string text, Font font, int align = Element.ALIGN_CENTER)
    {
        var cell = new PdfPCell(new Phrase(text, font))
        {
            HorizontalAlignment = align,
            PaddingLeft = 5,
            PaddingTop = 5,
            PaddingRight = 5,
            Border = Rectangle.NO_BORDER
        };
        table.AddCell(cell);
    }
}