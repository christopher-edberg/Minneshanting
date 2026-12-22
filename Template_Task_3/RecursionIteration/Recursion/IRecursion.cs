using System;
using System.Collections.Generic;
using System.Text;

namespace Template_Task_3.RecursionIteration.Recursion
{
    internal interface IRecursion : IRecursionIterative
    {
        public int Factorial(int n);

        public int RecursiveOddWithTrace(int n);

        public int RecursiveOddWithDepth(int n, int depth);
    }
}
