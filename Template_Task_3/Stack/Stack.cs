using System;
using System.Collections.Generic;
using System.Text;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;

namespace Template_Task_3.Stack
{
    internal class Stack
    {
        private ProductDictionary _products;
        private HistoryOfSales _historyOfSales;
        private LogList _logList;
        private CustomerQueues _customerQueues;
        

        public Stack(ProductDictionary products,HistoryOfSales historyOfSales, LogList logList, CustomerQueues customerQueues)
        {
            _products = products;
            _historyOfSales = historyOfSales;
            _logList = logList;
            _customerQueues = customerQueues;
        }
        // ============================================================
        // DEL 3 - STACK OCH FÖRSÄLJNING
        // ============================================================

        public void SellProduct()//List<string> logMessages,Queue<Customer> customerQueue,Dictionary<string,Product> products, Stack<Sale> saleHistory)
        {
            // 
            // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
            // Använd Peek för att se vilken kund som står först (utan att ta bort dem).
            // Läs in produktkod.
            // Slå upp produkten med TryGetValue.
            // Kontrollera att produkten finns i lager (Stock > 0).
            // Minska produktens Stock med 1.
            // Skapa ett Sale-objekt med produktinfo och kundens namn.
            // Lägg Sale-objektet på saleHistory med Push.
            // Lägg till ett loggmeddelande i logMessages.
            //
            // Extra:
            // Bestäm om kunden ska tas bort från kön efter köp eller inte.
            // Motivera ditt val i kommentar.
            if (_customerQueues.CustomerQueue.Count == 0) Console.WriteLine($"customerQueue är tom. {Environment.NewLine}");
            else
            {
                Customer c = _customerQueues.CustomerQueue.Peek();
                string code = InputHelpers.ReadString($"Skriv in produktkod.{Environment.NewLine}").ToUpper();
                bool ok = _products.Products.TryGetValue(code, out var product);
                if (ok && product!.Stock == 0) Console.WriteLine("Produkten är tyvärr redan slut.");
                else if (ok)
                {
                    product!.Stock--;
                    Sale s = new(code, product.Name, product.Price, c.Name);
                    _historyOfSales.SaleHistory.Push(s);
                    _logList.LogMessages.Add($"{product.Name} har sålts till {c.Name}.");
                }
                else Console.WriteLine("Felaktig produktkod.");

            }
            //Tar inte bort kunden, en kund bör inte vara begränsad till att köpa 1 produkt per gång, ingen vill väl stå i kö för varje enstaka produkt.
            //Console.WriteLine("TODO: Implementera SellProduct.");

            // Fråga:
            // Varför sparar vi försäljningar i en Stack?
            Console.WriteLine("Svar: Vi använder en stack för att lätt kunna ångra den senaste försäljningen.");
        }

        public void UndoLastSale()//List<string> logMessages,Dictionary<string,Product> products,Stack<Sale> saleHistory)
        {
            //Console.WriteLine("TODO: Implementera UndoLastSale.");

            // 
            // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
            // Om den inte är tom:
            // Använd Pop för att hämta och ta bort senaste försäljningen.
            // Slå upp produkten i products med försäljningens ProductCode.
            // Öka produktens Stock med 1.
            // Logga vad som ångrades i logMessages.
            if (_historyOfSales.SaleHistory.Count == 0) Console.WriteLine("SaleHistory är tom.");
            else
            {
                Sale s = _historyOfSales.SaleHistory.Pop();
                //Console.WriteLine("Skriv in produktkod.");
                //string code = InputHelpers.ReadString("Skriv in produktkod.").ToUpper();
                //bool ok = products.TryGetValue(code, out var product);

                Product p = _products.Products[s.ProductCode];
                p.Stock++;
                _logList.LogMessages.Add($"Försäljning av {p.Name} har ångrats.");

            }
            // Fråga:
            // Vad betyder LIFO?
            Console.WriteLine("Svar: Last in, first out; Det objekt som las till sist kommer bli det första att konsumeras.");
        }

        public static void ReverseTextLab()
        {
            Console.WriteLine("=== Stack-labb: vänd text ===");
            // Console.WriteLine("TODO: Implementera ReverseTextLab.");

            // 
            // Läs in en text från användaren.
            // Skriv ut texten bakofram använd en lämplig collektion.
            string s = InputHelpers.ReadString("Skriv in en text.");
            Stack<char> st = new();
            foreach (char c in s) st.Push(c);
            while (st.Count > 0) Console.Write(st.Pop());
        }
    }
}
