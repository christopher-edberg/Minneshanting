using System;
using System.Collections.Generic;
using System.Text;
using Template_Task_3.Helpers;
using Template_Task_3.Logging;

namespace Template_Task_3.UI
{
    internal static class UI
    {
        internal static void MenuLoop()
        {
            bool running = true;
            do
            {
                PrintMenu();

                Console.Write("Välj: ");
                string choice = Helpers.InputHelpers.ReadLine;

                Console.WriteLine();

                switch (choice)
                {
                    case MenuConstants.ShowProducts:
                        Dictionary.Dictionary.PrintProducts();
                        break;

                    case MenuConstants.FindProduct:
                        Dictionary.Dictionary.FindProduct();
                        break;

                    case MenuConstants.AddProduct:
                        Dictionary.Dictionary.AddProduct();
                        break;

                    case MenuConstants.ChangeStock:
                        Dictionary.Dictionary.ChangeStock();
                        break;

                    case MenuConstants.GetBetterPrice:
                        Console.Write("Ange produktkod: ");
                        decimal res =Dictionary.Dictionary.GetPriceBetter(Helpers.InputHelpers.ReadLine.ToUpper());
                        Console.WriteLine($"Cost: {res}");
                        break;

                    case MenuConstants.AddCustomerToQueue:
                        Queue.Queue.AddCustomerToQueue();
                        break;

                    case MenuConstants.ServeNextCustomer:
                        Queue.Queue.ServeNextCustomer();
                        break;

                    case MenuConstants.PrintCustomerQueue:
                        Queue.Queue.PrintCustomerQueue();
                        break;

                    case MenuConstants.SellProduct:
                        Stack.Stack.SellProduct();
                        break;

                    case MenuConstants.UndoLastSale:
                        Stack.Stack.UndoLastSale();
                        break;

                    case MenuConstants.PrintLog:
                        Logging.Log.PrintLog();
                        break;

                    case MenuConstants.ArrayLab:
                        Array.Array.ArrayLab();
                        break;

                    case MenuConstants.ListLab:
                        ListLabs.ListLabs.ListLab();
                        break;

                    case MenuConstants.ReverseTextLab:
                        Stack.Stack.ReverseTextLab();
                        break;

                    case MenuConstants.WordCountLab:
                        Blandat_Stack_Heap.WordCount.WordCountLab();
                        break;

                    case MenuConstants.ParenthesesLab:
                        Blandat_Stack_Heap.Stack.ParenthesesLab();
                        break;

                    case MenuConstants.MemoryLab:
                        Blandat_Stack_Heap.MemoryLabs.MemoryLab();
                        break;

                    case MenuConstants.RecursionLab:
                        RecursionIteration.RecursionLabs.RecursionLabs.RecursionLab();
                        break;

                    case MenuConstants.SaveLogToFile:
                        Log.SaveLogToFile();
                        break;

                    case MenuConstants.Exit:
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Felaktigt val.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
                Console.ReadKey();
                Console.Clear();
            }
            while (running);
        }

        internal static void PrintMenu()
        {
            Console.WriteLine(MenuConstants.Title);
            Console.WriteLine();

            foreach (MenuItem item in MenuConstants.Items)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine();
        }
    }
}
