using System;
using System.Collections.Generic;
using System.Text;

namespace Template_Task_3.ListLabs
{
    internal class ListLabs
    {
        public static void ListLab()
        {
            Console.WriteLine("=== List-labb ===");

            List<string> shoppingList = new List<string>();

            PrintListInfo(shoppingList, "Start");

            shoppingList.Add("Mjölk");
            PrintListInfo(shoppingList, "Efter Mjölk");

            shoppingList.Add("Bröd");
            PrintListInfo(shoppingList, "Efter Bröd");

            shoppingList.Add("Smör");
            PrintListInfo(shoppingList, "Efter Smör");

            shoppingList.Add("Ost");
            PrintListInfo(shoppingList, "Efter Ost");

            shoppingList.Add("Yoghurt");
            PrintListInfo(shoppingList, "Efter Yoghurt");

            shoppingList.Remove("Smör");
            PrintListInfo(shoppingList, "Efter Remove");

            // 
            // Lägg till minst 4 egna varor med en loop.
            // Skriv ut hela listan.
            for (int i = 0; i < 8; i++) shoppingList.Add("RedBull");
            //foreach(var p in shoppingList) Console.WriteLine(p);
            PrintListInfo(shoppingList, "Efter addition");
            // Fråga 1:
            // Vad betyder Count?
            Console.WriteLine("Svar 1: Det ger antalet element som listan innehåller.");

            // Fråga 2:
            // Vad betyder Capacity?
            Console.WriteLine("Svar 2: Max antal element som listan kan hålla vid nuvarande storlek innan den måste expandera.");

            // Fråga 3:
            // Varför ökar inte Capacity med exakt 1 varje gång?
            Console.WriteLine("Svar 3: Antagligen för att det är dyrt i termer av prestanda att resiza och ordna om minne.");

            // Fråga 4:
            // Minskar Capacity automatiskt när element tas bort?
            Console.WriteLine("Svar 4: Nej, enligt vad jag kan hitta i dokumentationen så minskar den aldrig automatiskt, man kan trimma listan själv.");
        }

        static void PrintListInfo(List<string> list, string message)
        {
            Console.WriteLine($"{message}: Count = {list.Count}, Capacity = {list.Capacity}");
        }
    }
}
