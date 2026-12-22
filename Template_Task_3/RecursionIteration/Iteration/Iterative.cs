using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Template_Task_3.RecursionIteration.Iteration
{
    public class Iterative : IIterative
    {
        public int Even(int n)
        {
            // 
            // Om n <= 0, kasta ArgumentException.
            // Använd en for-loop för att räkna fram det n:te jämna talet.
            //
            // Exempel:
            // IterativeEven(1) = 2
            // IterativeEven(2) = 4
            // IterativeEven(3) = 6
            if (n <= 0) throw new ArgumentException("n måste vara större än 0.");
            int even = 0;
            for (int i = 0; i < n; i++)
            {
                even += 2;
            }
            return even;
        }
        public int Odd(int n)
        {
            if (n <= 0) throw new ArgumentException("n måste vara större än 0.");
            int odd = 1;
            for (int i = 1; i < n; i++)
            {
                odd += 2;
            }
            return odd;
        }
        public int Sum(int n)
        {
            // 
            // Summera alla tal från 1 till n med en loop.
            int sum = 0;
            for (int i = n; i > 0; i--)
            {
                sum += i;
            }
            return sum;
        }
        public int Fibonacci(int n)
        {
            // 
            // Implementera Fibonacci med loop.
            // Denna version ska vara mer minnesvänlig än den rekursiva.
            int second = 1;
            int first = 0;
            for (int i = 1; i < n; i++)
            {
                int curr = first + second;
                first = second;
                second = curr;
            }
            return second;
        }
    }
}
