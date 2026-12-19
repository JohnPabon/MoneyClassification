using System;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;
using System.IO;
using System.Globalization;

QuestPDF.Settings.License = LicenseType.Community;

namespace MoneyClassification
{


    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;

    class StartApp
    {
        private readonly List<MoneyHistory> histories = new();

        private readonly CultureInfo culture =
            CultureInfo.GetCultureInfo("es-CO");

        public static void Main(string[] args)
        {
            QuestPDF.Settings.License = LicenseType.Community;

            StartApp app = new StartApp();

            app.CreateHistories();
            app.RegisterMoneyRecords();
            app.ShowSummary();

            app.GeneratePdfReport();

            Console.WriteLine("\nPresione cualquier tecla para salir.");
            Console.ReadKey();
        }


        private DateTime ReadReportDate(string message)
        {
            while (true)
            {
                Console.Write(message);

                string input = Console.ReadLine() ?? "";

                if (DateTime.TryParseExact(
                    input,
                    "dd/MM/yyyy",
                    CultureInfo.GetCultureInfo("es-CO"),
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Fecha inválida. Ejemplo: 15/12/2026");
            }
        }

        public void GeneratePdfReport()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("       GENERAR REPORTE PDF");
            Console.WriteLine("================================");

            DateTime startDate = ReadReportDate(
                "Fecha inicial (dd/MM/yyyy): "
            );

            DateTime endDate = ReadReportDate(
                "Fecha final (dd/MM/yyyy): "
            );

            if (endDate < startDate)
            {
                Console.WriteLine(
                    "La fecha final no puede ser anterior a la inicial."
                );
                return;
            }

            string directory = Path.Combine(
                AppContext.BaseDirectory,
                "Reports"
            );

            Directory.CreateDirectory(directory);

            string fileName =
                $"Reporte_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.pdf";

            string outputPath = Path.Combine(directory, fileName);

            try
            {
                FinancialReportGenerator generator =
                    new FinancialReportGenerator();

                generator.Generate(
                    histories,
                    startDate,
                    endDate,
                    outputPath
                );

                Console.WriteLine("\n¡Reporte generado correctamente!");
                Console.WriteLine($"Ubicación: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Error al generar el PDF: {ex.Message}"
                );
            }
        }


        // Generar fecha
        private DateTime ReadMovementDate()
        {
            while (true)
            {
                Console.Write(
                    "Fecha del movimiento (dd/MM/yyyy) " +
                    "[Enter para usar hoy]: "
                );

                string input = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrEmpty(input))
                    return DateTime.Now;

                if (DateTime.TryParseExact(
                    input,
                    "dd/MM/yyyy",
                    CultureInfo.GetCultureInfo("es-CO"),
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }

                Console.WriteLine(
                    "Fecha inválida. Utilice el formato dd/MM/yyyy."
                );
            }
        }


        // Crear historiales
        public void CreateHistories()
        {
            Console.WriteLine("Ingrese los nombres de los historiales separados por '-'.");
            Console.WriteLine("Ejemplo: Personal - Negocio - Hogar - Ahorros\n");

            while (true)
            {
                Console.Write("Historiales: ");

                string input = Console.ReadLine() ?? "";

                string[] names = input.Split(
                    '-',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries
                );

                if (names.Length == 0)
                {
                    Console.WriteLine("Debe ingresar al menos un historial.\n");
                    continue;
                }

                foreach (string name in names.Distinct(
                    StringComparer.OrdinalIgnoreCase))
                {
                    histories.Add(new MoneyHistory(name));
                }

                break;
            }

            Console.WriteLine("\nHistoriales creados:");

            for (int i = 0; i < histories.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {histories[i].Name}");
            }
        }

        // Registrar movimientos financieros
        public void RegisterMoneyRecords()
        {
            bool continueRegistration = true;

            while (continueRegistration)
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("       NUEVO MOVIMIENTO");
                Console.WriteLine("================================");

                Console.Write("\nDescripción del movimiento: ");
                string description = ReadRequiredText();

                decimal amount = ReadAmount();

                MoneyType type = ReadMoneyType();

                PaymentMethod payment = ReadPaymentMethod();

                MoneyHistory history = SelectHistory();

                MoneyRecord record = new MoneyRecord
                {
                    Description = description,
                    Amount = amount,
                    Type = type,
                    Payment = payment,
                    Date = ReadMovementDate()
                };

                history.Records.Add(record);

                Console.WriteLine("\n¡Movimiento registrado correctamente!");

                Console.WriteLine(
                    $"Historial: {history.Name}\n" +
                    $"Tipo: {type}\n" +
                    $"Valor: {amount.ToString("C", culture)}"
                );

                continueRegistration = AskToContinue();
            }
        }

        // Validar descripción
        private string ReadRequiredText()
        {
            while (true)
            {
                string value = Console.ReadLine()?.Trim() ?? "";

                if (!string.IsNullOrWhiteSpace(value))
                    return value;

                Console.Write("Este campo es obligatorio. Intente nuevamente: ");
            }
        }

        // Validar precio
        private decimal ReadAmount()
        {
            while (true)
            {
                Console.Write("Valor del movimiento: $");

                string input = Console.ReadLine() ?? "";

                if (decimal.TryParse(
                    input,
                    NumberStyles.Number,
                    culture,
                    out decimal amount) && amount > 0)
                {
                    return amount;
                }

                Console.WriteLine("Ingrese un valor válido mayor que cero.");
            }
        }

        // Seleccionar entrada o salida
        private MoneyType ReadMoneyType()
        {
            while (true)
            {
                Console.WriteLine("\n¿Qué tipo de movimiento desea registrar?");
                Console.WriteLine("1. Ingreso (dinero que entra)");
                Console.WriteLine("2. Gasto (dinero que sale)");

                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        return MoneyType.Income;

                    case "2":
                        return MoneyType.Expense;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        // Seleccionar método de pago
        private PaymentMethod ReadPaymentMethod()
        {
            while (true)
            {
                Console.WriteLine("\n¿Cuál fue el medio de pago?");
                Console.WriteLine("1. Efectivo");
                Console.WriteLine("2. Nequi");

                Console.Write("Seleccione una opción: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        return PaymentMethod.Cash;

                    case "2":
                        return PaymentMethod.Nequi;

                    default:
                        Console.WriteLine("Seleccione 1 o 2.");
                        break;
                }
            }
        }

        // Seleccionar historial
        private MoneyHistory SelectHistory()
        {
            while (true)
            {
                Console.WriteLine("\n¿A qué historial desea asociar este movimiento?");

                for (int i = 0; i < histories.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {histories[i].Name}");
                }

                Console.Write("Número del historial: ");

                if (int.TryParse(Console.ReadLine(), out int option) &&
                    option >= 1 &&
                    option <= histories.Count)
                {
                    return histories[option - 1];
                }

                Console.WriteLine("Seleccione un número de historial válido.");
            }
        }

        // Preguntar si desea continuar
        private bool AskToContinue()
        {
            while (true)
            {
                Console.Write("\n¿Desea registrar otro movimiento? (S/N): ");

                string response = Console.ReadLine()?.Trim().ToUpper() ?? "";

                if (response == "S")
                    return true;

                if (response == "N")
                    return false;

                Console.WriteLine("Respuesta no válida. Ingrese S o N.");
            }
        }

        // Mostrar resumen
        public void ShowSummary()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine("       RESUMEN FINANCIERO");
            Console.WriteLine("================================");

            foreach (MoneyHistory history in histories)
            {
                decimal income = history.Records
                    .Where(r => r.Type == MoneyType.Income)
                    .Sum(r => r.Amount);

                decimal expenses = history.Records
                    .Where(r => r.Type == MoneyType.Expense)
                    .Sum(r => r.Amount);

                decimal balance = income - expenses;

                Console.WriteLine($"\nHistorial: {history.Name}");
                Console.WriteLine($"Ingresos: {income.ToString("C", culture)}");
                Console.WriteLine($"Gastos: {expenses.ToString("C", culture)}");
                Console.WriteLine($"Saldo: {balance.ToString("C", culture)}");

                Console.WriteLine("\nMovimientos:");

                foreach (MoneyRecord record in history.Records)
                {
                    Console.WriteLine(
                        $"{record.Date:dd/MM/yyyy HH:mm} | " +
                        $"{record.Description} | " +
                        $"{record.Type} | " +
                        $"{record.Payment} | " +
                        $"{record.Amount.ToString("C", culture)}"
                    );
                }
            }
        }
    }

    // Representa un historial financiero
    public class MoneyHistory
    {
        public string Name { get; set; }

        public List<MoneyRecord> Records { get; set; } = new();

        public MoneyHistory(string name)
        {
            Name = name;
        }
    }

    // Representa un movimiento financiero
    public class MoneyRecord
    {
        public string Description { get; set; } = "";

        public decimal Amount { get; set; }

        public MoneyType Type { get; set; }

        public PaymentMethod Payment { get; set; }

        public DateTime Date { get; set; }
    }

    // Tipos de movimiento
    public enum MoneyType
    {
        Income,
        Expense
    }

    // Métodos de pago
    public enum PaymentMethod
    {
        Cash,
        Nequi
    }

}