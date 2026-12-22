using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;

namespace Template_Task_3.Dictionary
{
    internal class Dictionary
    {

        private ProductDictionary _products;
        private LogList _logList;

        public Dictionary(ProductDictionary products, LogList logList)
        {
            _products = products;
            _logList = logList;
        }
        // ============================================================
        // DEL 1 - PRODUKTER OCH DICTIONARY
        // ============================================================

        public void SeedProducts()
        {
            // Exempel på hur du lägger till en produkt i dictionaryn:
            // products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
            //
            // Lägg till minst 10 produkter i products-dictionaryn.
            // Välj egna koder, namn, priser och lagersaldon.
            Dictionary<string,Product>products = _products.Products;
            products["TE"] = new Product("TE", "Te", 15.45M, 10);
            products["SOCKER"] = new Product("SOCKER", "Socker", 20.45M, 15);
            products["PAPPER"] = new Product("PAPPER", "Papper", 5.45M, 165);
            products["VANTAR"] = new Product("VANTAR", "Vantar", 12.45M, 17);
            products["HAMMARE"] = new Product("HAMMARE", "Hammare", 25.45M, 13);
            products["SPADE"] = new Product("SPADE", "Spade", 4.45M, 15);
            products["UTOMHUS POOL"] = new Product("UTOMHUS POOL", "Utomhus pool", 3100, 11);
            products["GLÖDLAMPA"] = new Product("GLÖDLAMPA", "Glödlampa", 50, 5);
            products["BANAN"] = new Product("BANAN", "Banan", 4.5M, 0);
            products["KARAFF"] = new Product("KARAFF", "Karaff", 12.45M, 2);
            products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);

        }

        public void PrintProducts(/*Dictionary<string, Product> products*/)
        {
            Console.WriteLine("=== Produkter ===");


            // Loopa igenom dictionaryn products.
            // Skriv ut varje produkt.
            // Räkna även ut totalt lagervärde.
            // Lagervärde för en produkt:
            // product.Price * product.Stock
            foreach (var item in _products.Products)
            {
                decimal value = item.Value.Price * item.Value.Stock;
                Console.WriteLine($"{item.Value}");
                Console.WriteLine($"Lagervärde: {value}");
            }

            // Fråga:
            // Varför passar Dictionary bra för ett produktregister?
            Console.WriteLine("Svar: Ett dictionary eller hashtable är passande då man kan ha en nyckel som definierar objektet, detta gör det väldigt enkelt att hitta svaret på ett prestandavänligt sätt (tror det är O(1) i C# också?). \r\n" +
                "Allt man behöver veta är produktkoden så kan man enkelt och snabbt få ut sitt objekt utan att behöva iterera genom en list för att hitta det. ");
            //Ett dictionary eller hashtable är passande då man kan ha en nyckel som definierar objektet, detta gör det väldigt enkelt att hitta svaret på ett prestandavänligt sätt (tror det är O(1) i C# också?).
            //Allt man behöver veta är produktkoden så kan man enkelt och snabbt få ut sitt objekt utan att behöva iterera genom en list för att hitta det. 
        }

        public void FindProduct(/*Dictionary<string, Product> products*/)
        {
            Console.Write("Ange produktkod: ");


            // 
            // Hämta produktens code
            // Gör koden till stora bokstäver med .ToUpper()
            // Slå upp produkten med TryGetValue
            // Om produkten finns, skriv ut den.
            // Om produkten saknas, skriv ett felmeddelande.
            string code = InputHelpers.ReadString("Skriv in produktkod.").ToUpper();
            bool ok = _products.Products.TryGetValue(code, out var product);
            Console.WriteLine(ok ? product : "Produkten existerar ej");
            //Console.WriteLine("TODO: Implementera FindProduct.");

            // Fråga:
            // Varför är TryGetValue bättre än att skriva products[code] direkt?
            Console.WriteLine("Svar: TryGetValue är en bättre lösning av 2 anledningar.\r\n Den första anledningen är att om man försöker hämta ett värde direkt för en nyckel som inte existerar så får man ett exception: KeyNotFoundException vilket crashar programmet.");
            //TryGetValue är en bättre lösning av 2 anledningar, den första anledningen är att om man försöker hämta ett värde direkt för en nyckel som inte existerar så får man ett exception: KeyNotFoundException vilket crashar programmet,
            //anledning 2 är att man får en bool som säger om värdet existerar eller inte. Vi kan då använda detta för att undvika null errors och liknande. Vi förhindrar helt enkelt att programmet crashar genom osäkra operationer.
        }

        public void AddProduct(/*List<string> logMessages, Dictionary<string, Product> products*/)
        {
            //Console.WriteLine("TODO: Implementera AddProduct.");

            // 
            // Läs in produktkod.
            // Gör produktkoden till stora bokstäver med .ToUpper().
            // Kontrollera om koden redan finns i products — skriv felmeddelande om den gör det.
            // Läs in namn.
            // Läs in pris (använd InputHelpers.ReadDecimal).
            // Läs in lagersaldo (använd InputHelpers.ReadInt).
            // Skapa ett Product-objekt.
            // Lägg till produkten i products-dictionaryn.
            // Lägg till ett loggmeddelande i logMessages.
            string code = InputHelpers.ReadString("Skriv in produktkod.").ToUpper();
            bool ok = _products.Products.TryGetValue(code, out var product);
            if (ok) Console.WriteLine("Produkten existerar redan!");
            else
            {
                string name = InputHelpers.ReadString($"Skriv in produktnamn.{Environment.NewLine}");
                decimal price = InputHelpers.ReadDecimal($"Skriv in priset.{Environment.NewLine}");
                int stock = InputHelpers.ReadInt($"Skriv in lagersaldo.{Environment.NewLine}");
                Product p = new (code, name, price, stock);
                _products.Products[code] = p;
                _logList.LogMessages.Add($"Produkten med kod {code} har lagts till.");
            }
            // Fråga:
            // Vad är nyckeln och vad är värdet i products?
            Console.WriteLine("Svar: Nyckeln är en sträng i stora bokstäver. Alltså Code, Värdet i products är en instans av product class.");
        }

        public void ChangeStock(/*List<string> logMessages,Dictionary<string, Product> products*/)
        {
            //Console.WriteLine("TODO: Implementera ChangeStock.");
            // 
            // Läs in produktkod.
            // Slå upp produkten med TryGetValue.
            // Läs in nytt lagersaldo från användaren.
            // Validera
            // Ändra produktens Stock. Validera även i product
            // 
            // Logga ändringen.
            string code = InputHelpers.ReadString("Skriv in produktkod.").ToUpper();
            bool ok = _products.Products.TryGetValue(code, out var product);
            if (ok)
            {
                int oldValue = product!.Stock;
                do
                {
                    int newValue = InputHelpers.ReadInt($"Skriv in ett nytt antal för lagersaldo.{Environment.NewLine}");
                    if (newValue < 0) Console.WriteLine("Felaktigt värde! Bara värden noll eller högre är tillåtna!");
                    else
                    {
                        product.Stock = newValue;
                        if (product.VerifyChangeStock(newValue)) break;
                        else Console.WriteLine("Saldot uppdaterades ej korrekt. Försök igen!");
                    }
                } while (ok);
                _logList.LogMessages.Add($"Lagersaldot för produkten: {code} har uppdaterat från {oldValue} till {product.Stock}");
            }
            else Console.WriteLine("Felaktig produktkod.");

        }

        static decimal GetPriceBad(string code)
        {
            if (code == "KAF")
            {
                return 15;
            }
            else if (code == "TE")
            {
                return 12;
            }
            else if (code == "BUL")
            {
                return 18;
            }
            else if (code == "MCK")
            {
                return 35;
            }
            else
            {
                return -1;
            }
        }

        public decimal GetPriceBetter(string code /*Dictionary<string,Product> products*/)
        {
            // 
            // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
            // Samma fyra produkter och priser som i GetPriceBad ska finnas.
            // Använd TryGetValue för att slå upp priset.
            // Returnera priset om koden finns, annars -1.
            //
            // Jämför sedan de två metoderna — vad händer om du behöver lägga till
            // en femte produkt? Vilken metod är enklare att utöka?
            Dictionary<string, int> dict = new();
            dict["TE"] = 12;
            dict["KAF"] = 15;
            dict["BUL"] = 18;
            dict["MCK"] = 35;
            bool ok = _products.Products.TryGetValue(code, out var product);


            // Fråga:
            // Varför är Dictionary-lösningen bättre än många if/else-satser?
            Console.WriteLine("Svar: Dictionary lösningen är mycket bättre då den tillåter oss att expandera koden för nya produkter mycket lättare till skillnad " +
                "från att hårdkoda värden i nästade if-satser, med dictionary kan vi lägga till dem i prislistan direct när product objektet skapas utan att behöva skriva ny kod för varje objekt.");

            return ok ? product!.Price : -1;
        }
    }
}
