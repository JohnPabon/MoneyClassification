
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;
using MoneyClassification;

public class FinancialReportGenerator
{
    private readonly CultureInfo culture =
        CultureInfo.GetCultureInfo("es-CO");

    public void Generate(
        List<MoneyHistory> histories,
        DateTime startDate,
        DateTime endDate,
        string outputPath)
    {
        var records = histories
            .SelectMany(history =>
                history.Records.Select(record => new
                {
                    History = history.Name,
                    Record = record
                }))
            .Where(x =>
                x.Record.Date >= startDate.Date &&
                x.Record.Date < endDate.Date.AddDays(1))
            .OrderBy(x => x.Record.Date)
            .ToList();

        decimal totalIncome = records
            .Where(x => x.Record.Type == MoneyType.Income)
            .Sum(x => x.Record.Amount);

        decimal totalExpense = records
            .Where(x => x.Record.Type == MoneyType.Expense)
            .Sum(x => x.Record.Amount);

        decimal balance = totalIncome - totalExpense;

        Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(9));

                // Encabezado
                page.Header().Column(column =>
                {
                    column.Item()
                        .Text("REPORTE FINANCIERO")
                        .FontSize(20)
                        .Bold();

                    column.Item()
                        .Text($"Período: {startDate:dd/MM/yyyy} - {endDate:dd/MM/yyyy}");

                    column.Item()
                        .PaddingBottom(10)
                        .LineHorizontal(1);
                });

                page.Content().Column(column =>
                {
                    // Resumen general
                    column.Item().Text("1. RESUMEN GENERAL")
                        .FontSize(13).Bold();

                    column.Item().PaddingTop(8).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        AddSummaryRow(table, "Total ingresos", Format(totalIncome));
                        AddSummaryRow(table, "Total gastos", Format(totalExpense));
                        AddSummaryRow(table, "Balance neto", Format(balance));
                        AddSummaryRow(table, "Cantidad de movimientos",
                            records.Count.ToString());
                    });

                    // Totales por método de pago
                    column.Item().PaddingTop(20)
                        .Text("2. RESUMEN POR MEDIO DE PAGO")
                        .FontSize(13).Bold();

                    column.Item().PaddingTop(8).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        TableHeader(table, "Medio de pago",
                            "Ingresos", "Gastos", "Saldo");

                        foreach (PaymentMethod method in Enum.GetValues<PaymentMethod>())
                        {
                            var methodRecords = records
                                .Where(x => x.Record.Payment == method)
                                .ToList();

                            decimal income = methodRecords
                                .Where(x => x.Record.Type == MoneyType.Income)
                                .Sum(x => x.Record.Amount);

                            decimal expense = methodRecords
                                .Where(x => x.Record.Type == MoneyType.Expense)
                                .Sum(x => x.Record.Amount);

                            table.Cell().Element(CellStyle)
                                .Text(method.ToString());

                            table.Cell().Element(CellStyle)
                                .Text(Format(income));

                            table.Cell().Element(CellStyle)
                                .Text(Format(expense));

                            table.Cell().Element(CellStyle)
                                .Text(Format(income - expense));
                        }
                    });

                    // Totales por clasificación
                    column.Item().PaddingTop(20)
                        .Text("3. RESUMEN POR CLASIFICACIÓN")
                        .FontSize(13).Bold();

                    column.Item().PaddingTop(8).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        TableHeader(table, "Clasificación",
                            "Ingresos", "Gastos", "Saldo");

                        foreach (var group in records.GroupBy(x => x.History))
                        {
                            decimal income = group
                                .Where(x => x.Record.Type == MoneyType.Income)
                                .Sum(x => x.Record.Amount);

                            decimal expense = group
                                .Where(x => x.Record.Type == MoneyType.Expense)
                                .Sum(x => x.Record.Amount);

                            table.Cell().Element(CellStyle).Text(group.Key);
                            table.Cell().Element(CellStyle).Text(Format(income));
                            table.Cell().Element(CellStyle).Text(Format(expense));
                            table.Cell().Element(CellStyle).Text(Format(income - expense));
                        }
                    });

                    // Detalle de movimientos
                    column.Item().PaddingTop(20)
                        .Text("4. DETALLE DE MOVIMIENTOS")
                        .FontSize(13).Bold();

                    column.Item().PaddingTop(8).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.5f);
                            columns.RelativeColumn(1.1f);
                            columns.RelativeColumn(1);
                        });

                        TableHeader(table,
                            "Fecha",
                            "Descripción",
                            "Clasificación",
                            "Tipo",
                            "Valor");

                        foreach (var item in records)
                        {
                            table.Cell().Element(CellStyle)
                                .Text(item.Record.Date.ToString("dd/MM/yyyy"));

                            table.Cell().Element(CellStyle)
                                .Text(item.Record.Description);

                            table.Cell().Element(CellStyle)
                                .Text(item.History);

                            table.Cell().Element(CellStyle)
                                .Text(item.Record.Type == MoneyType.Income
                                    ? "Entrada"
                                    : "Salida");

                            table.Cell().Element(CellStyle)
                                .Text(Format(item.Record.Amount));
                        }
                    });
                });

                // Pie de página
                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Página ");
                    text.CurrentPageNumber();
                    text.Span(" de ");
                    text.TotalPages();
                });
            });
        }).GeneratePdf(outputPath);
    }

    private string Format(decimal amount)
    {
        return amount.ToString("C0", culture);
    }

    private static void AddSummaryRow(
        TableDescriptor table,
        string label,
        string value)
    {
        table.Cell().Element(CellStyle).Text(label);
        table.Cell().Element(CellStyle).Text(value).Bold();
    }

    private static void TableHeader(
        TableDescriptor table,
        params string[] headers)
    {
        foreach (string header in headers)
        {
            table.Cell()
                .Element(CellStyle)
                .Background(Colors.Grey.Lighten2)
                .Text(header)
                .Bold();
        }
    }

    private static IContainer CellStyle(IContainer container)
    {
        return container
            .BorderBottom(0.5f)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(5);
    }
}
