using System;
using System.Collections.Generic;
using System.Text;

namespace Template_Task_3.RecursionIteration.RecursionLabs
{
    internal class RecursionLabs
    {
        // ============================================================
        // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
        // ============================================================
        static string ReadLine => Console.ReadLine() ?? string.Empty;
        public static void RecursionLab()
        {
            Console.WriteLine("=== Rekursion och iteration ===");

            Console.Write("Ange n: ");

            if (!int.TryParse(ReadLine, out int n))
            {
                Console.WriteLine("Du måste skriva ett heltal.");
                return;
            }

            if (n <= 0)
            {
                Console.WriteLine("n måste vara större än 0.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"RecursiveOdd({n}) = {RecursionIteration.Recursion.Recursion.RecursiveOdd(n)}");

            // 
            // När du har implementerat metoderna nedan kan du avkommentera raderna.

            Console.WriteLine($"RecursiveEven({n}) = {RecursionIteration.Recursion.Recursion.RecursiveEven(n)}");
            Console.WriteLine($"IterativeEven({n}) = {RecursionIteration.Iteration.Iterative.IterativeEven(n)}");
            Console.WriteLine($"FactorialRecursive({n}) = {RecursionIteration.Recursion.Recursion.FactorialRecursive(n)}");
            Console.WriteLine($"SumRecursive({n}) = {RecursionIteration.Recursion.Recursion.SumRecursive(n)}");
            Console.WriteLine($"SumIterative({n}) = {RecursionIteration.Iteration.Iterative.SumIterative(n)}");//{RecursionIteration.Iterative.SumIterative(n)}");
            Console.WriteLine($"FibonacciRecursive({n}) = {RecursionIteration.Recursion.Recursion.FibonacciRecursive(n)}");
            Console.WriteLine($"FibonacciIterative({n}) = {RecursionIteration.Iteration.Iterative.FibonacciIterative(n)}");

            Console.WriteLine();
            Console.WriteLine("Trace av rekursion:");
            RecursionIteration.Recursion.Recursion.RecursiveOddWithTrace(n);

            Console.WriteLine();
            Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
            RecursionIteration.Recursion.Recursion.RecursiveOddWithDepth(n, 0);

            // Fråga 1:
            // Vad är ett basfall?
            Console.WriteLine("Svar 1: Det är ett värde där vi vill sluta det rekursiva beteendet och istället returnera ett värde. T.ex. 1 eller 0.");

            // Fråga 2:
            // Varför måste en rekursiv metod ha ett basfall?
            Console.WriteLine("Svar 2: Annars kommer den inte ta slut tills programmet troligtvis kraschar.");

            // Fråga 3:
            // Vad händer på stacken när en metod anropar sig själv?
            Console.WriteLine("Svar 3: Den pushar en till stack frame på stacken för varje call.");

            // Fråga 4:
            // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
            Console.WriteLine("Svar 4: Iteration, då den endast använder sig av 3 ints för värden medans den rekursiva skapar nya stack frames på stacken för varje anrop samtidigt som den måste hålla koll på alla värden från tidigare anrop. ");
        }
    }
}
