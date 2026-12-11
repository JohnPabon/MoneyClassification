using System;

namespace MoneyClassification
{
    class StartApp
    {
        List<string> moneyRecords = new List<string>();
        string[] formQuestions = [
            "Descripción de pago",
            "Precio total",

        ];


        public static void Main(string[] args)
        {
            
            Console.Write("Digite cada historial a crear separado por -: ");
            string[] histories = Console.ReadLine().Trim().Split("-");
            Console.WriteLine("Historiales de clasificación: " + string.Join("", histories));

        }

        public static void makeQuestionMoneyRecord()
        {
            
        }
    }
}