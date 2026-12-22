using System;
using System.Collections.Generic;
using System.Text;

namespace Template_Task_3.Array
{
    public static class Array
    {
        // ============================================================
        // DEL 5 - ARRAY
        // ============================================================

        public static void ArrayLab()
        {
            Console.WriteLine("=== Array-labb ===");

            string[] weekdays = ["Måndag", "Tisdag", "Onsdag", "Torsdag", "Fredag"];

            // 
            // Skriv ut alla veckodagar med en for-loop.
            // Tips: använd weekdays.Length för att veta hur många element det finns.
            for (int i = 0; i < weekdays.Length; i++)
            {
                Console.WriteLine($"{weekdays[i]} ");
            }
            // 
            // Skriv ut alla veckodagar med foreach.
            foreach (string weekday in weekdays)
            {
                Console.WriteLine($"{weekday} ");
            }
            //Console.WriteLine("TODO: Implementera utskrifter i ArrayLab.");

            // Fråga 1:
            // När passar en array bättre än en List?
            Console.WriteLine("Svar 1: När man vet storleken innan och man inte behöver att den expanderar dynamiskt.");

            // Fråga 2:
            // Vad händer om du försöker skriva weekdays[5]?

            Console.WriteLine("Svar 2: IndexOutOfRangeException");

            // Fråga 3:
            // Varför måste arrayens storlek anges från början?
            Console.WriteLine("Svar 3: För den allokeras inte dynamiskt, den ligger i minnet i följd.");
        }
    }
}
