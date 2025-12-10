using System;
using System.Collections.Generic;
//using System.ComponentModel;
using System.Linq;
//using System.Reflection.Metadata;
using System.Threading.Tasks;
using AGENDAMENTOS.BACKEND.APPLICATION.DOMAIN.WeeklyReport;
using AGENDAMENTOS.BACKEND.APPLICATION.Services;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;


namespace AGENDAMENTOS.BACKEND.INFRA.PdfGenerators
{
    public class PdfGenerator : IPdfGenerator
    {
        public PdfGenerator()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }
        public async Task<byte[] > GeneretePdf(WeeklyReportDTO reportDTO)
        {
            IContainer CellStyle(IContainer container)
            {
                return container.PaddingVertical(4).PaddingLeft(4);
            }

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(25);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily(Fonts.Arial));


                    page.Header().Column(header =>
                    {
                        header.Item().Text("Relatório Semanal Consolidado").SemiBold().FontSize(18).FontColor(Colors.Blue.Darken2);
                        header.Item().PaddingBottom(10).Text($"Periodo: Última Semana").FontSize(11);
                        header.Item().LineHorizontal(1);
                    });

                    page.Content().PaddingVertical(10).Column(column =>
                    {
                        column.Spacing(15);
                        column.Item().Text("Dados Consolidados").SemiBold().FontSize(14).Underline();

                        column.Item().Table(table =>
                       {
                           table.ColumnsDefinition(columns =>
                           {
                               columns.RelativeColumn(1);
                               columns.RelativeColumn(2);
                           });
                           table.Cell().Element(CellStyle).Text("Nome:");
                           table.Cell().Element(CellStyle).Text(reportDTO.CollaboratorName);

                           table.Cell().Element(CellStyle).Text("Email:");
                           table.Cell().Element(CellStyle).Text(reportDTO.CollaboratorEmail);

                           table.Cell().Element(CellStyle).Text("Categoria:");
                           table.Cell().Element(CellStyle).Text(reportDTO.CategoryName);
                       });

                        column.Item().PaddingTop(15).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                        column.Item().PaddingBottom(5).Text("Resumo de Turnos e Valores")
                        .SemiBold().FontSize(14).Underline();

                        column.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(1);
                                columns.RelativeColumn(2);
                            });
                            table.Cell().Element(CellStyle).Text("Turnos Reservados:");
                            table.Cell().Element(CellStyle).Text(reportDTO.ReservedShifts.ToString());

                            table.Cell().Element(CellStyle).Text("Turnos Concluídos:");
                            table.Cell().Element(CellStyle).Text(reportDTO.CompletedShifts.ToString());

                            table.Cell().Element(CellStyle).Text("Horas Totais:");
                            table.Cell().Element(CellStyle).Text($"{reportDTO.TotalHours:F2}h");
                            table.Cell().Element(CellStyle).Text("Valor Total:");
                            table.Cell().Element(CellStyle)
                            .Text($"CVE {reportDTO.TotalValue:F2}")
                            .Bold().FontColor(Colors.Green.Darken2);
                        });
                        column.Item().PaddingTop(20).Text("Detalhes e Observações dos Turnos").SemiBold().FontSize(14).Underline();

                        column.Item().Table(table =>
                        {

                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(2); // Início
                                columns.RelativeColumn(2); // Fim
                                columns.RelativeColumn(2); // Status
                                columns.RelativeColumn(2); // Valor
                                columns.RelativeColumn(4); // Observações
                            });

                            table.Header(header =>
                           {
                               header.Cell().BorderBottom(1).Padding(5).Text("Início").SemiBold();
                               header.Cell().BorderBottom(1).Padding(5).Text("Fim").SemiBold();
                               header.Cell().BorderBottom(1).Padding(5).Text("Status").SemiBold();
                               header.Cell().BorderBottom(1).Padding(5).AlignRight().Text("Valor (CVE)").SemiBold();
                               header.Cell().BorderBottom(1).Padding(5).Text("Observações").SemiBold();
                           });

                            foreach (var shift in reportDTO.SchedulingsDetails)
                            {
                                table.Cell().Padding(5).Text(shift.Start.ToString("dd/MM HH:mm"));
                                table.Cell().Padding(5).Text(shift.End.ToString("dd/MM HH:mm"));


                                table.Cell().Padding(5).Text(shift.Status)
                                .FontColor(shift.Status == "CONCLUIDO" ? Colors.Green.Darken2 : Colors.Orange.Darken2);

                                table.Cell().Padding(5).AlignRight().Text($"{shift.CalculatedValue:F2}");
                                table.Cell().Padding(5).Text(shift.Observations);
                            }
                        });
                    });
                    page.Footer().Column(footerColumn =>
                    {
                        footerColumn.Item().LineHorizontal(1);

                        footerColumn.Item().PaddingTop(10) 
                        .Text(x =>
                        {
                           x.Span("Gerado por AGENDAMENTOS.BACKEND | ").FontSize(9);
                           x.CurrentPageNumber();
                           x.Span(" / ");
                           x.TotalPages();
                        });
                    });

                });
            });
            return document.GeneratePdf();
        }
    };
}