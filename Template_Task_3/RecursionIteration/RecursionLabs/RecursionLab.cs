using System;
using System.Collections.Generic;
using System.Text;
using Template_Task_3.RecursionIteration.Iteration;
using Template_Task_3.RecursionIteration.Recursion;

namespace Template_Task_3.RecursionIteration.RecursionLabs
{
    internal static class RecursionLabs
    {
        // ============================================================
        // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
        // ============================================================
        
        public static void RecursionLab()
        {
            Console.WriteLine("=== Rekursion och iteration ===");

            Console.Write("Ange n: ");

            if (!int.TryParse(Helpers.InputHelpers.ReadLine, out int n))
            {
                Console.WriteLine("Du måste skriva ett heltal.");
                return;
            }

            if (n <= 0)
            {
                Console.WriteLine("n måste vara större än 0.");
                return;
            }
            IRecursion rec = new Recursion.Recursion();
            IIterative itr = new Iteration.Iterative();
            Console.WriteLine();
            Console.WriteLine($"RecursiveOdd({n}) = {rec.Odd(n)}");
            Console.WriteLine($"IterativeOdd({n}) = {itr.Odd(n)}");

            // 
            // När du har implementerat metoderna nedan kan du avkommentera raderna.

            Console.WriteLine($"RecursiveEven({n}) = {rec.Even(n)}");
            Console.WriteLine($"IterativeEven({n}) = {itr.Even(n)}");
            Console.WriteLine($"FactorialRecursive({n}) = {rec.Factorial(n)}");
            Console.WriteLine($"SumRecursive({n}) = {rec.Sum(n)}");
            Console.WriteLine($"SumIterative({n}) = {itr.Sum(n)}");//{RecursionIteration.Iterative.SumIterative(n)}");
            Console.WriteLine($"FibonacciRecursive({n}) = {rec.Fibonacci(n)}");
            Console.WriteLine($"FibonacciIterative({n}) = {itr.Fibonacci(n)}");

            Console.WriteLine();
            Console.WriteLine("Trace av rekursion:");
            rec.RecursiveOddWithTrace(n);

            Console.WriteLine();
            Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
            rec.RecursiveOddWithDepth(n, 0);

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
