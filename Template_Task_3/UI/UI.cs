using System;
using System.Collections.Generic;
using System.Text;
using Template_Task_3.Helpers;
using Template_Task_3.Logging;

//using Dict = Template_Task_3.Dictionary.Dictionary;
using Que = Template_Task_3.Queue.Queue;
//using St = Template_Task_3.Stack.Stack;
using BSH = Template_Task_3.Blandat_Stack_Heap;

namespace Template_Task_3.UI
{
    internal static class UI
    {
        internal static void MenuLoop()
        {
            ProductDictionary products = new();
            LogList logList = new LogList();
            CustomerQueues customerQueues = new CustomerQueues();
            HistoryOfSales historyOfSales = new HistoryOfSales();
            Dictionary .Dictionary Dict = new(products,logList);
            Stack.Stack st = new(products, historyOfSales, logList,customerQueues);
            Dict.SeedProducts();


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
                        Dict.PrintProducts();
                        break;

                    case MenuConstants.FindProduct:
                        Dict.FindProduct();
                        break;

                    case MenuConstants.AddProduct:
                        Dict.AddProduct();
                        break;

                    case MenuConstants.ChangeStock:
                        Dict.ChangeStock();
                        break;

                    case MenuConstants.GetBetterPrice:
                        Console.Write("Ange produktkod: ");
                        decimal res = Dict.GetPriceBetter(Helpers.InputHelpers.ReadLine.ToUpper());
                        Console.WriteLine($"Cost: {res}");
                        break;

                    case MenuConstants.AddCustomerToQueue:
                        Que.AddCustomerToQueue(logList.LogMessages,customerQueues.CustomerQueue);
                        break;

                    case MenuConstants.ServeNextCustomer:
                        Que.ServeNextCustomer(logList.LogMessages, customerQueues.CustomerQueue);
                        break;

                    case MenuConstants.PrintCustomerQueue:
                        Que.PrintCustomerQueue(customerQueues.CustomerQueue);
                        break;

                    case MenuConstants.SellProduct:
                        st.SellProduct();
                        break;

                    case MenuConstants.UndoLastSale:
                        st.UndoLastSale();
                        break;

                    case MenuConstants.PrintLog:
                        Logging.Log.PrintLog(logList.LogMessages);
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
                        BSH.WordCount.WordCountLab();
                        break;

                    case MenuConstants.ParenthesesLab:
                        BSH.Stack.ParenthesesLab();
                        break;

                    case MenuConstants.MemoryLab:
                        BSH.MemoryLabs.MemoryLab();
                        break;

                    case MenuConstants.RecursionLab:
                        RecursionIteration.RecursionLabs.RecursionLabs.RecursionLab();
                        break;

                    case MenuConstants.SaveLogToFile:
                        Log.SaveLogToFile(logList.LogMessages);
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
