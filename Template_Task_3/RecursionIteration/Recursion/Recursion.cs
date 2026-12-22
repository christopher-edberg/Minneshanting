using System;
using System.Collections.Generic;
using System.Text;

namespace Template_Task_3.RecursionIteration.Recursion
{
    public class Recursion : IRecursion
    {
        public int Odd(int n)
        {
            if (n <= 0)
            {
                throw new ArgumentException("n måste vara större än 0.");
            }

            if (n == 1)
            {
                return 1;
            }

            return Odd(n - 1) + 2;
        }

        public int Even(int n)
        {
            // 
            // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
            // Om n == 1, returnera 2.
            // Annars returnera RecursiveEven(n - 1) + 2.
            //
            // Exempel:
            // RecursiveEven(1) = 2
            // RecursiveEven(2) = 4
            // RecursiveEven(3) = 6
            if (n <= 0) throw new ArgumentException("n måste vara större än 0.");
            if (n == 1) return 2;

            return Even(n - 1) + 2;
        }



        public  int Factorial(int n)
        {
            // 
            // Fakultet:
            // 5! = 5 * 4 * 3 * 2 * 1 = 120
            //
            // Om n < 0, kasta ArgumentException.
            // Om n == 0 eller n == 1, returnera 1.
            // Annars returnera n * FactorialRecursive(n - 1).
            if (n <= 0) throw new ArgumentException("n måste vara större än 0.");
            if (n == 1 || n == 0) return 1;
            return n * Factorial(n - 1);
        }

        public int Sum(int n)
        {
            // 
            // Summera alla tal från 1 till n med rekursion.
            //
            // SumRecursive(5)
            // = 5 + 4 + 3 + 2 + 1
            // = 15
            if (n == 0) return 0;
            if (n == 1) return 1;
            return n + Sum(n - 1);
        }



        public int Fibonacci(int n)
        {
            // 
            // Fibonacci:
            // 0, 1, 1, 2, 3, 5, 8, 13 ...
            //
            // Om n < 0, kasta ArgumentException.
            // Om n == 0, returnera 0.
            // Om n == 1, returnera 1.
            // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).
            if (n < 0) throw new ArgumentException("n måste vara större än 0.");
            if (n == 0) return 0;
            if (n == 1) return 1;
            return Fibonacci(n - 1) + Fibonacci(n - 2);
        }



        public  int RecursiveOddWithTrace(int n)
        {
            Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

            if (n == 1)
            {
                Console.WriteLine("Basfall nått. Returnerar 1.");
                return 1;
            }

            int result = RecursiveOddWithTrace(n - 1) + 2;

            Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

            return result;
        }

        public  int RecursiveOddWithDepth(int n, int depth)
        {
            string indentation = new string(' ', depth * 2);

            Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

            //
            // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
            // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
            // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
            // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?
            //Tydlig callstack.
            if (n == 1)
            {
                Console.WriteLine("\t Basfall nått. Returnerar 1.");
                return 1;
            }
            int res = RecursiveOddWithDepth(n - 1, depth + 1);
            Console.WriteLine($"{indentation} {res}");
            return res;
        }
    }
}
