using System;
using System.Collections.Generic;
using System.Text;

namespace Template_Task_3.Blandat_Stack_Heap
{
    public static class Stack
    {
        // ============================================================
        // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
        // ============================================================

        public static void ParenthesesLab()
        {
            Console.WriteLine("=== Kontrollera parenteser ===");

            // Testfall att prova:
            // ([{}])                         true
            // ({)}                           false
            // List<int> lista = new();       true
            // (]                             false
            // ((()))                         true
            // (()                            false
            // (                              false
            // )                              false
            Console.WriteLine("Skriv en kodrad eller parentessträng:");
            string input = Helpers.InputHelpers.ReadLine; // ReadLine;

            //
            bool isCorrect = CheckParentheses(input);

            if (isCorrect)
            {
                Console.WriteLine("Strängen är välformad.");
            }
            else
            {
                Console.WriteLine("Strängen är INTE välformad.");
            }


        }
        static bool CheckParentheses(string text)
        {
            // 
            // Använd en Stack<char> och en Dictionary<char, char>.
            //
            // Tips Dictionary:
            // Låt dictionaryn mappa varje stängande parentes till sin matchande öppnare.
            // Det gör matchningskontrollen till en enkel uppslagning istället för flera if-satser.
            //
            // Tips Stack:
            // Stacken håller reda på vilka öppnare du sett men ännu inte stängt.
            // Tänk på vad LIFO innebär här — varför är det precis rätt egenskap för det här problemet?
            //
            Dictionary<char, char> dict = new Dictionary<char, char>();
            dict.Add(']', '[');
            dict.Add(')', '(');
            dict.Add('}', '{');
            dict.Add('>', '<');
            Stack<char> stack = new Stack<char>();
            bool proper = true;
            foreach (char c in text)
            {
                bool exists = dict.TryGetValue(c, out char curr);
                if (c == '[' || c == '(' || c == '{' || c == '<') stack.Push(c);
                else if (stack.Count > 0 && exists && stack.Peek() == dict[c]) stack.Pop();
                else if (exists)
                {
                    proper = false;
                    break;
                }
            }
            // Fråga:
            // Varför är Dictionary + Stack bättre än bara Stack med if/else för matchningen?
            Console.WriteLine("Svar: Vi slipper flera if-satser som behöver kolla för varje specifikt tecken, gör det lättare att expandera i framtiden för fler tecken också.");

            return stack.Count == 0 && proper ? true : false;
        }
    }
}
