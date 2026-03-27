using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SugarEveSystem.Models;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace SugarEveSystem.Services
{
    public class PdfService
    {
        public byte[] GenerateChecklistPdf(string titulo, string evento, string fecha, string hrLlegada, string hrEvento, string hrRetiro, string encargado, List<string> items, List<string> extras, string logoPath)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(1, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    // HEADER
                    page.Header().Row(row =>
                    {
                        row.RelativeItem().Column(col =>
                        {
                            col.Item().Text("Sugar Eve").FontSize(24).ExtraBold().FontColor("#e91e8c");
                            col.Item().Text("Checklist de Servicio").FontSize(14).SemiBold().FontColor(Colors.Grey.Darken2);
                        });

                        if (File.Exists(logoPath))
                        {
                            row.ConstantItem(60).Image(logoPath);
                        }
                    });

                    // CONTENT
                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // Event Details Box
                        col.Item().Border(0.5f).BorderColor(Colors.Pink.Lighten3).Padding(10).Background(Colors.Pink.Lighten5).Column(details =>
                        {
                            details.Item().Row(r => {
                                r.RelativeItem().Text(t => { t.Span("EVENTO: ").FontSize(9).Bold().FontColor("#ad1457"); t.Span(evento).FontSize(10); });
                                r.RelativeItem().Text(t => { t.Span("FECHA: ").FontSize(9).Bold().FontColor("#ad1457"); t.Span(fecha).FontSize(10); });
                            });
                            
                            details.Item().PaddingTop(8).Row(r => {
                                r.RelativeItem(2).Text(t => { t.Span("ENCARGADO: ").FontSize(9).Bold().FontColor("#ad1457"); t.Span(encargado).FontSize(10).SemiBold(); });
                                r.RelativeItem().Text(t => { t.Span("LLEGADA: ").FontSize(9).Bold().FontColor("#ad1457"); t.Span(hrLlegada).FontSize(10); });
                                r.RelativeItem().Text(t => { t.Span("EVENTO: ").FontSize(9).Bold().FontColor("#ad1457"); t.Span(hrEvento).FontSize(10); });
                                r.RelativeItem().Text(t => { t.Span("RETIRO: ").FontSize(9).Bold().FontColor("#ad1457"); t.Span(hrRetiro).FontSize(10); });
                            });
                        });

                        col.Item().PaddingTop(15).Text("CHECKLIST DE SERVICIO: " + titulo.ToUpper()).FontSize(12).Bold().FontColor("#880e4f");
                        
                        // Checklist Table
                        col.Item().PaddingTop(10).Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(40);
                                columns.RelativeColumn();
                            });

                            foreach (var item in items)
                            {
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(" [  ] ").SemiBold();
                                table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(item);
                            }
                        });

                        // Extras Section
                        if (extras != null && extras.Any())
                        {
                            col.Item().PaddingTop(30).Text("Elementos Extras").FontSize(14).Bold().FontColor("#ad1457");
                            col.Item().PaddingTop(10).Table(table =>
                            {
                                table.ColumnsDefinition(columns =>
                                {
                                    columns.ConstantColumn(40);
                                    columns.RelativeColumn();
                                });

                                foreach (var extra in extras)
                                {
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(" [  ] ").SemiBold();
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten3).Padding(5).Text(extra);
                                }
                            });
                        }

                        col.Item().PaddingTop(50).Text("Notas adicionales:").Italic().FontColor(Colors.Grey.Medium);
                        col.Item().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).PaddingVertical(20).Text("");
                    });

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Pagina ");
                        x.CurrentPageNumber();
                    });
                });
            });

            return document.GeneratePdf();
        }
    }
}
