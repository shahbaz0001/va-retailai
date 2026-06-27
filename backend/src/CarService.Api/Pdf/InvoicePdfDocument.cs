using CarService.Application.Invoices.Dtos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CarService.Api.Pdf;

public class InvoicePdfDocument : IDocument
{
    private readonly InvoiceDto _invoice;

    public InvoicePdfDocument(InvoiceDto invoice)
    {
        _invoice = invoice;
    }

    public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

    public void Compose(IDocumentContainer container)
    {
        container.Page(page =>
        {
            page.Margin(30);
            page.Size(PageSizes.A4);
            page.DefaultTextStyle(x => x.FontSize(11));

            page.Header().Row(row =>
            {
                row.RelativeItem().Text("Car Service Invoice").SemiBold().FontSize(18);
                row.ConstantItem(200).AlignRight().Column(col =>
                {
                    col.Item().Text($"Invoice No: {_invoice.InvoiceNo}").SemiBold();
                    col.Item().Text($"Vehicle: {_invoice.VehicleNumber}");
                    col.Item().Text($"Status: {_invoice.PaymentStatus}");
                });
            });

            page.Content().PaddingTop(20).Column(col =>
            {
                col.Spacing(10);

                col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                        columns.ConstantColumn(120);
                    });

                    void Row(string label, string value)
                    {
                        table.Cell().PaddingVertical(4).Text(label).SemiBold();
                        table.Cell().PaddingVertical(4).AlignRight().Text(value);
                    }

                    Row("Subtotal", _invoice.Subtotal.ToString("0.00"));
                    Row($"GST ({_invoice.TaxRatePercent:0.##}%)", _invoice.TaxAmount.ToString("0.00"));
                    Row("Total", _invoice.TotalAmount.ToString("0.00"));
                });

                col.Item().LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                col.Item().Text("Thank you for your business.").Italic().FontColor(Colors.Grey.Darken2);
            });

            page.Footer().AlignCenter().Text(x =>
            {
                x.Span("Generated on ");
                x.Span(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm 'UTC'")).SemiBold();
            });
        });
    }
}

