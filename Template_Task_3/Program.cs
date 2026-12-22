using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.Logging;
using Template_Task_3.StackAndHeap;
using Template_Task_3.RecursionIteration.Iteration;

namespace Template_Task_3;

internal class Program : Log
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    //static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {

        Dictionary.Dictionary.SeedProducts(products);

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
                    Dictionary.Dictionary.PrintProducts(products);
                    break;

                case MenuConstants.FindProduct:
                    Dictionary.Dictionary.FindProduct(products);
                    break;

                case MenuConstants.AddProduct:
                    Dictionary.Dictionary.AddProduct(logMessages,products);
                    break;

                case MenuConstants.ChangeStock:
                    Dictionary.Dictionary.ChangeStock(logMessages,products);
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    Dictionary.Dictionary.GetPriceBetter(Helpers.InputHelpers.ReadLine.ToUpper(),products);
                    break;

                case MenuConstants.AddCustomerToQueue:
                    Queue.Queue.AddCustomerToQueue(logMessages, customerQueue);
                    break;

                case MenuConstants.ServeNextCustomer:
                    Queue.Queue.ServeNextCustomer(logMessages,customerQueue);
                    break;

                case MenuConstants.PrintCustomerQueue:
                    Queue.Queue.PrintCustomerQueue(customerQueue);
                    break;

                case MenuConstants.SellProduct:
                    Stack.Stack.SellProduct(logMessages,customerQueue,products,saleHistory);
                    break;

                case MenuConstants.UndoLastSale:
                    Stack.Stack.UndoLastSale(logMessages,products,saleHistory);
                    break;

                case MenuConstants.PrintLog:
                    Logging.Log.PrintLog(logMessages);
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
                    Log.SaveLogToFile(logMessages);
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

    static void PrintMenu()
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
