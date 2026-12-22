using System;
using System.Collections.Generic;
using System.Text;
using Template_Task_3.DemoClasses;

namespace Template_Task_3
{
    internal class Variables
    {

        // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
        public static Dictionary<string, Product> products = new Dictionary<string, Product>();

        // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
        public static List<string> logMessages = new List<string>();

        // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
        public static Queue<Customer> customerQueue = new Queue<Customer>();

        // Stack: LIFO — används för att kunna ångra den senaste försäljningen
        public static Stack<Sale> saleHistory = new Stack<Sale>();
    }
}
