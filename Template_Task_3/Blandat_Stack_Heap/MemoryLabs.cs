using System;
using System.Collections.Generic;
using System.Text;
using Template_Task_3.DemoClasses;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3.Blandat_Stack_Heap
{
    public static class MemoryLabs
    {
        // ============================================================
        // DEL 8 - STACKEN OCH HEAPEN
        // ============================================================

        public static void MemoryLab()
        {
            Console.WriteLine("=== Value type: int ===");

            int number1 = 10;
            int number2 = number1;

            number2 = 99;

            Console.WriteLine($"number1: {number1}");
            Console.WriteLine($"number2: {number2}");

            Console.WriteLine();
            Console.WriteLine("=== Value type: struct ===");

            ScoreValue score1 = new ScoreValue(10);
            ScoreValue score2 = score1;

            score2.Points = 99;

            Console.WriteLine($"score1.Points: {score1.Points}");
            Console.WriteLine($"score2.Points: {score2.Points}");

            Console.WriteLine();
            Console.WriteLine("=== Reference type: class ===");

            ScoreReference refScore1 = new ScoreReference(10);
            ScoreReference refScore2 = refScore1;

            refScore2.Points = 99;

            Console.WriteLine($"refScore1.Points: {refScore1.Points}");
            Console.WriteLine($"refScore2.Points: {refScore2.Points}");

            Console.WriteLine();
            Console.WriteLine("=== Reference type: Product ===");

            Product product1 = new Product("KAF", "Kaffe", 15, 20);
            Product product2 = product1;

            product2.Stock = 0;

            Console.WriteLine(product1);
            Console.WriteLine(product2);

            // Fråga 1:
            // Varför ändras inte number1 när number2 ändras?
            Console.WriteLine("Svar 1: Value type kopierar endast värde inte referens.");

            // Fråga 2:
            // Varför ändras inte score1.Points när score2.Points ändras?
            Console.WriteLine("Svar 2: Structs är value types i C# och kopierar därför värde. Hela strukten kopieras och skapas en ny instans vid assignment.");

            // Fråga 3:
            // Varför ändras product1.Stock när product2.Stock ändras?
            Console.WriteLine("Svar 3: Den är en reference till ett objekt på heap och därför ändras då de pekar på samma objekt.");

            // Fråga 4:
            // Är Product en value type eller reference type?
            Console.WriteLine("Svar 4: Klasser är en reference type.");

            // Fråga 5:
            // Vad ligger på heapen i Product-exemplet?
            Console.WriteLine("Svar 5: En product, product1 och product2 pekar på samma objekt.");

            // Fråga 6:
            // Vad innebär det att två variabler kan peka på samma objekt?
            Console.WriteLine("Svar 6: Deras referenser innehåller samma minnesaddress. T.ex. att skriva ner sin husaddress på typ olika papper. Om huset ändras så ändras ju det oavsett var addressen är nerskriven.");

            // Fråga 7:
            // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
            Console.WriteLine("Svar 7: En stack som datastruktur kan ändras i storlek dynamiskt medans en stack i minnet har en strikt storlek 1 MB. En stack som datastruktur håller även data för programmet medan Memory stack håller methodcalls, och local variables etc..");
        }
    }
}
