using System;
using System.Collections.Generic;
using System.Text;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;

namespace Template_Task_3.Queue
{
    internal static class Queue
    {
        // ============================================================
        // DEL 2 - QUEUE
        // ============================================================

        public static void AddCustomerToQueue()//List<string> logMessages, Queue<Customer>customerQueue)
        {
            //Console.WriteLine("TODO: Implementera AddCustomerToQueue.");

            // 
            // Läs in kundens namn (använd InputHelpers.ReadString).
            // Skapa ett Customer-objekt med namnet.
            // Lägg kunden i customerQueue med Enqueue.
            // Skriv ut att kunden lagts till och vilken plats i kön de har.
            // Lägg till ett loggmeddelande i logMessages.
            string name = InputHelpers.ReadString($"Skriv in ditt namn.{Environment.NewLine}");
            Customer c = new(name);
            Variables.customerQueue.Enqueue(c);
            Console.WriteLine($"{name} har lagts till i customerQueue på plats {Variables.customerQueue.Count}.");
            Variables.logMessages.Add($"{name} har lagts till i customerQueue på plats {Variables.customerQueue.Count}.");
            // Fråga:
            // Vad betyder FIFO?
            Console.WriteLine("Svar: First in first out. Det objekt som har lagts till först är först att användas.");
        }

        public static void ServeNextCustomer()//List<string> logMessages, Queue<Customer> customerQueue)
        {
            //Console.WriteLine("TODO: Implementera ServeNextCustomer.");

            // 
            // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
            // Om den inte är tom:
            // Använd Dequeue för att ta bort och hämta den första kunden.
            // Skriv ut vilken kund som blev betjänad.
            // Lägg till ett loggmeddelande i logMessages.
            if (Variables.customerQueue.Count == 0) Console.WriteLine($"customerQueue är tom. {Environment.NewLine}");
            else
            {
                Customer customer = Variables.customerQueue.Dequeue();
                Console.WriteLine($"Kund med namn {customer.Name} blev betjänad.");
                Variables.logMessages.Add($"{customer.Name} har blivit betjänad.");
            }
            // Fråga:
            // Varför passar Queue bättre än Stack för en kundkö?
            Console.WriteLine("Svar: För att stack är LIFO, man vill ju inte att den som var där först ska vänta längst. Inte bra för affärerna.");
        }

        public static void PrintCustomerQueue()//Queue<Customer> customerQueue)
        {
            Console.WriteLine("=== Kundkö ===");

            // 
            // Om customerQueue är tom, skriv att kön är tom.
            // Annars: loopa igenom customerQueue med en räknare.
            // Skriv ut platsnummer, namn och tidsstämpel för varje kund.
            //
            // Exempel:
            // 1. Kalle (2026-05-26 10:01)
            // 2. Greta (2026-05-26 10:02)
            // 3. Stina (2026-05-26 10:03)
            //
            // Tips: foreach fungerar på Queue utan att ta bort elementen.
            if (Variables.customerQueue.Count == 0) Console.WriteLine($"customerQueue är tom. {Environment.NewLine}");
            else
            {
                int counter = 0;
                foreach (Customer customer in Variables.customerQueue)
                {
                    Console.WriteLine($"{++counter}. {customer.Name} ({customer.AddedAt})");
                }
            }
            //Console.WriteLine("TODO: Implementera PrintCustomerQueue.");
        }
    }
}
