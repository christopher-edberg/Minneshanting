using System.Reflection.Metadata.Ecma335;
using System.Xml.Linq;
using Template_Task_3.DemoClasses;
using Template_Task_3.Helpers;
using Template_Task_3.StackAndHeap;

namespace Template_Task_3;

internal class Program
{
    // Dictionary: snabb uppslagning av produkter via produktkod (key = kod, value = produkt)
    static Dictionary<string, Product> products = new Dictionary<string, Product>();

    // List: enkel logg över vad som hänt i programmet — ordnad och växer dynamiskt
    static List<string> logMessages = new List<string>();

    // Queue: FIFO — kunder betjänas i den ordning de ställde sig i kön
    static Queue<Customer> customerQueue = new Queue<Customer>();

    // Stack: LIFO — används för att kunna ångra den senaste försäljningen
    static Stack<Sale> saleHistory = new Stack<Sale>();

    static string ReadLine => Console.ReadLine() ?? string.Empty;

    static void Main(string[] args)
    {

        SeedProducts();

        bool running = true;

        do
        {
            PrintMenu();

            Console.Write("Välj: ");
            string choice = ReadLine;

            Console.WriteLine();

            switch (choice)
            {
                case MenuConstants.ShowProducts:
                    PrintProducts();
                    break;

                case MenuConstants.FindProduct:
                    FindProduct();
                    break;

                case MenuConstants.AddProduct:
                    AddProduct();
                    break;

                case MenuConstants.ChangeStock:
                    ChangeStock();
                    break;

                case MenuConstants.GetBetterPrice:
                    Console.Write("Ange produktkod: ");
                    GetPriceBetter(ReadLine.ToUpper());
                    break;

                case MenuConstants.AddCustomerToQueue:
                    AddCustomerToQueue();
                    break;

                case MenuConstants.ServeNextCustomer:
                    ServeNextCustomer();
                    break;

                case MenuConstants.PrintCustomerQueue:
                    PrintCustomerQueue();
                    break;

                case MenuConstants.SellProduct:
                    SellProduct();
                    break;

                case MenuConstants.UndoLastSale:
                    UndoLastSale();
                    break;

                case MenuConstants.PrintLog:
                    PrintLog();
                    break;

                case MenuConstants.ArrayLab:
                    ArrayLab();
                    break;

                case MenuConstants.ListLab:
                    ListLab();
                    break;

                case MenuConstants.ReverseTextLab:
                    ReverseTextLab();
                    break;

                case MenuConstants.WordCountLab:
                    WordCountLab();
                    break;

                case MenuConstants.ParenthesesLab:
                    ParenthesesLab();
                    break;

                case MenuConstants.MemoryLab:
                    MemoryLab();
                    break;

                case MenuConstants.RecursionLab:
                    RecursionLab();
                    break;

                case MenuConstants.SaveLogToFile:
                    SaveLogToFile();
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

    #region Dictionary

    // ============================================================
    // DEL 1 - PRODUKTER OCH DICTIONARY
    // ============================================================

    static void SeedProducts()
    {
        // Exempel på hur du lägger till en produkt i dictionaryn:
        // products["KAFFE"] = new Product("KAFFE", "Kaffe", 15.00m, 50);
        //
        // Lägg till minst 10 produkter i products-dictionaryn.
        // Välj egna koder, namn, priser och lagersaldon.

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

    static void PrintProducts()
    {
        Console.WriteLine("=== Produkter ===");


        // Loopa igenom dictionaryn products.
        // Skriv ut varje produkt.
        // Räkna även ut totalt lagervärde.
        // Lagervärde för en produkt:
        // product.Price * product.Stock
        foreach (var item in products)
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

    static void FindProduct()
    {
        Console.Write("Ange produktkod: ");


        // 
        // Hämta produktens code
        // Gör koden till stora bokstäver med .ToUpper()
        // Slå upp produkten med TryGetValue
        // Om produkten finns, skriv ut den.
        // Om produkten saknas, skriv ett felmeddelande.
        string code = InputHelpers.ReadString("Skriv in produktkod.").ToUpper();
        bool ok = products.TryGetValue(code, out var product);
        Console.WriteLine(ok ? product : "Produkten existerar ej");
        //Console.WriteLine("TODO: Implementera FindProduct.");

        // Fråga:
        // Varför är TryGetValue bättre än att skriva products[code] direkt?
        Console.WriteLine("Svar: TryGetValue är en bättre lösning av 2 anledningar.\r\n Den första anledningen är att om man försöker hämta ett värde direkt för en nyckel som inte existerar så får man ett exception: KeyNotFoundException vilket crashar programmet.");
        //TryGetValue är en bättre lösning av 2 anledningar, den första anledningen är att om man försöker hämta ett värde direkt för en nyckel som inte existerar så får man ett exception: KeyNotFoundException vilket crashar programmet,
        //anledning 2 är att man får en bool som säger om värdet existerar eller inte. Vi kan då använda detta för att undvika null errors och liknande. Vi förhindrar helt enkelt att programmet crashar genom osäkra operationer.
    }

    static void AddProduct()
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
        bool ok = products.TryGetValue(code, out var product);
        if (ok) Console.WriteLine("Produkten existerar redan!");
        else
        {
            string name = InputHelpers.ReadString($"Skriv in produktnamn.{Environment.NewLine}");
            decimal price = InputHelpers.ReadDecimal($"Skriv in priset.{Environment.NewLine}");
            int stock = InputHelpers.ReadInt($"Skriv in lagersaldo.{Environment.NewLine}");
            Product p = new Product(code, name, price, stock);
            products[code] = p;
            logMessages.Add($"Produkten med kod {code} har lagts till.");
        }
        // Fråga:
        // Vad är nyckeln och vad är värdet i products?
        Console.WriteLine("Svar: Nyckeln är en sträng i stora bokstäver. Alltså Code, Värdet i products är en instans av product class.");
    }

    static void ChangeStock()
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
        bool ok = products.TryGetValue(code, out var product);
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
            logMessages.Add($"Lagersaldot för produkten: {code} har uppdaterat från {oldValue} till {product.Stock}");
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

    static decimal GetPriceBetter(string code)
    {
        // 
        // Skriv om GetPriceBad med en lokal Dictionary istället för if/else.
        // Samma fyra produkter och priser som i GetPriceBad ska finnas.
        // Använd TryGetValue för att slå upp priset.
        // Returnera priset om koden finns, annars -1.
        //
        // Jämför sedan de två metoderna — vad händer om du behöver lägga till
        // en femte produkt? Vilken metod är enklare att utöka?
        Dictionary<string, int> dict = new Dictionary<string, int>();
        dict["TE"] = 12;
        dict["KAF"] = 15;
        dict["BUL"] = 18;
        dict["MCK"] = 35;
        bool ok = products.TryGetValue(code, out var product);


        // Fråga:
        // Varför är Dictionary-lösningen bättre än många if/else-satser?
        Console.WriteLine("Svar: Dictionary lösningen är mycket bättre då den tillåter oss att expandera koden för nya produkter mycket lättare till skillnad " +
            "från att hårdkoda värden i nästade if-satser, med dictionary kan vi lägga till dem i prislistan direct när product objektet skapas utan att behöva skriva ny kod för varje objekt.");

        return ok ? product!.Price : -1;
    }

    #endregion

    #region Queue

    // ============================================================
    // DEL 2 - QUEUE
    // ============================================================

    static void AddCustomerToQueue()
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
        customerQueue.Enqueue(c);
        Console.WriteLine($"{name} har lagts till i customerQueue på plats {customerQueue.Count}.");
        logMessages.Add($"{name} har lagts till i customerQueue på plats {customerQueue.Count}.");
        // Fråga:
        // Vad betyder FIFO?
        Console.WriteLine("Svar: First in first out. Det objekt som har lagts till först är först att användas.");
    }

    static void ServeNextCustomer()
    {
        //Console.WriteLine("TODO: Implementera ServeNextCustomer.");

        // 
        // Kontrollera om customerQueue är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Dequeue för att ta bort och hämta den första kunden.
        // Skriv ut vilken kund som blev betjänad.
        // Lägg till ett loggmeddelande i logMessages.
        if (customerQueue.Count == 0) Console.WriteLine($"customerQueue är tom. {Environment.NewLine}");
        else
        {
            Customer customer = customerQueue.Dequeue();
            Console.WriteLine($"Kund med namn {customer.Name} blev betjänad.");
            logMessages.Add($"{customer.Name} har blivit betjänad.");
        }
        // Fråga:
        // Varför passar Queue bättre än Stack för en kundkö?
        Console.WriteLine("Svar: För att stack är LIFO, man vill ju inte att den som var där först ska vänta längst. Inte bra för affärerna.");
    }

    static void PrintCustomerQueue()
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
        if (customerQueue.Count == 0) Console.WriteLine($"customerQueue är tom. {Environment.NewLine}");
        else
        {
            int counter = 0;
            foreach (Customer customer in customerQueue)
            {
                Console.WriteLine($"{++counter}. {customer.Name} ({customer.AddedAt})");
            }
        }
        //Console.WriteLine("TODO: Implementera PrintCustomerQueue.");
    }

    #endregion

    #region Stack

    // ============================================================
    // DEL 3 - STACK OCH FÖRSÄLJNING
    // ============================================================

    static void SellProduct()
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
        if (customerQueue.Count == 0) Console.WriteLine($"customerQueue är tom. {Environment.NewLine}");
        else
        {
            Customer c = customerQueue.Peek();
            string code = InputHelpers.ReadString($"Skriv in produktkod.{Environment.NewLine}").ToUpper();
            bool ok = products.TryGetValue(code, out var product);
            if (ok && product!.Stock == 0) Console.WriteLine("Produkten är tyvärr redan slut.");
            else if(ok)
            {
                product!.Stock--;
                Sale s = new(code, product.Name, product.Price, c.Name);
                saleHistory.Push(s);
                logMessages.Add($"{product.Name} har sålts till {c.Name}.");
            } else Console.WriteLine("Felaktig produktkod.");

        }
        //Tar inte bort kunden, en kund bör inte vara begränsad till att köpa 1 produkt per gång, ingen vill väl stå i kö för varje enstaka produkt.
        //Console.WriteLine("TODO: Implementera SellProduct.");

        // Fråga:
        // Varför sparar vi försäljningar i en Stack?
        Console.WriteLine("Svar: Vi använder en stack för att lätt kunna ångra den senaste försäljningen.");
    }

    static void UndoLastSale()
    {
        //Console.WriteLine("TODO: Implementera UndoLastSale.");

        // 
        // Kontrollera om saleHistory är tom — skriv meddelande om den är det.
        // Om den inte är tom:
        // Använd Pop för att hämta och ta bort senaste försäljningen.
        // Slå upp produkten i products med försäljningens ProductCode.
        // Öka produktens Stock med 1.
        // Logga vad som ångrades i logMessages.
        if (saleHistory.Count == 0) Console.WriteLine("SaleHistory är tom.");
        else
        {
            Sale s = saleHistory.Pop();
            //Console.WriteLine("Skriv in produktkod.");
            //string code = InputHelpers.ReadString("Skriv in produktkod.").ToUpper();
            //bool ok = products.TryGetValue(code, out var product);

            Product p = products[s.ProductCode];
            p.Stock++;
            logMessages.Add($"Försäljning av {p.Name} har ångrats.");

        }
        // Fråga:
        // Vad betyder LIFO?
        Console.WriteLine("Svar: Last in, first out; Det objekt som las till sist kommer bli det första att konsumeras.");
    }

    static void ReverseTextLab()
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

    #endregion

    #region List

    // ============================================================
    // DEL 4 - LIST
    // ============================================================

    static void PrintLog()
    {
        Console.WriteLine("=== Logg ===");

        //
        // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
        // Annars: loopa igenom logMessages och skriv ut varje meddelande.

        if (logMessages.Count == 0) Console.WriteLine("Inga loggmeddelanden finns.");
        else
        {
            foreach (var log in logMessages) Console.WriteLine(log);
        }

        // Fråga:
        // Varför passar List bra för loggmeddelanden?
        Console.WriteLine("Svar: För de lagras i ordning samt listan kan växa dynamiskt.");
    }

    static void ListLab()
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

    #endregion

    #region Array

    // ============================================================
    // DEL 5 - ARRAY
    // ============================================================

    static void ArrayLab()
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

    #endregion

    #region Blandat_Stack_Heap_mm

    // ============================================================
    // DEL 6 - DICTIONARY SOM RÄKNARE
    // ============================================================

    static void WordCountLab()
    {
        Console.WriteLine("=== Dictionary-labb: räkna ord ===");

        Console.WriteLine("Skriv en mening:");
        string text = ReadLine;

        //
        Dictionary<string, int> wordCounts = CountWords(text);

        Console.WriteLine("Resultat:");

        foreach (KeyValuePair<string, int> pair in wordCounts)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        // Fråga:
        // Varför passar Dictionary bra när vi ska räkna ord?
        Console.WriteLine("Svar: För vi får ett enkelt sätt att associera en int med en entry, alltså vi kan använda orden som nyckel för att komma åt vår integer specifikt för det ordet. Dictionary är även dynamisk så vi behöver inte veta storlek på text eller hårdkoda något.");
    }

    static Dictionary<string, int> CountWords(string text)
    {
        Dictionary<string, int> wordCounts = new Dictionary<string, int>();

        // 
        // Dela upp text i ord med string.Split.
        // Separera på: mellanslag (ett eller flera), punkt, !, ?, :, ;
        // Tips: string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
        //                                   StringSplitOptions.RemoveEmptyEntries);
        //
        // Loopa igenom orden.
        // Gör varje ord till gemener med .ToLower() så att "Hej" och "hej" räknas som samma.
        // Om ordet redan finns i wordCounts → öka värdet med 1.
        // Annars → lägg till ordet med värdet 1.
        string[] words = text.Split(new char[] { ' ', '.', '!', '?', ':', ';' },
                                           StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        foreach (string word in words)
        {

            bool ok = wordCounts.TryGetValue(word.ToLower(), out var s);
            if (ok)
            {
                wordCounts[word.ToLower()]++;
            }
            else
            {
                wordCounts.Add(word.ToLower(), 1);
            }
        }
        // Fråga:
        // Vad är nyckeln och vad är värdet i wordCounts?
        Console.WriteLine("Svar: Nyckeln är själva ordet, och värdet i wordCounts är antalet gånger vi har sett ordet i texten.");

        return wordCounts;
    }

    // ============================================================
    // DEL 7 - PARENTESKONTROLL - Använd lämpliga datastrukturer
    // ============================================================

    static void ParenthesesLab()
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
        string input = ReadLine;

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

    // ============================================================
    // DEL 8 - STACKEN OCH HEAPEN
    // ============================================================

    static void MemoryLab()
    {
        Console.WriteLine("=== Value type: int ===");

        int number1 = 10;
        int number2 = number1;

        number2 = 99;

        Console.WriteLine($"number1: {number1}");
        Console.WriteLine($"number2: {number2}");

        Console.WriteLine();
        Console.WriteLine("=== Value type: struct ===");

        ScoreValue score1 = new ScoreValue(10);
        ScoreValue score2 = score1;

        score2.Points = 99;

        Console.WriteLine($"score1.Points: {score1.Points}");
        Console.WriteLine($"score2.Points: {score2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: class ===");

        ScoreReference refScore1 = new ScoreReference(10);
        ScoreReference refScore2 = refScore1;

        refScore2.Points = 99;

        Console.WriteLine($"refScore1.Points: {refScore1.Points}");
        Console.WriteLine($"refScore2.Points: {refScore2.Points}");

        Console.WriteLine();
        Console.WriteLine("=== Reference type: Product ===");

        Product product1 = new Product("KAF", "Kaffe", 15, 20);
        Product product2 = product1;

        product2.Stock = 0;

        Console.WriteLine(product1);
        Console.WriteLine(product2);

        // Fråga 1:
        // Varför ändras inte number1 när number2 ändras?
        Console.WriteLine("Svar 1: Value type kopierar endast värde inte referens.");

        // Fråga 2:
        // Varför ändras inte score1.Points när score2.Points ändras?
        Console.WriteLine("Svar 2: Structs är value types i C# och kopierar därför värde. Hela strukten kopieras och skapas en ny instans vid assignment.");

        // Fråga 3:
        // Varför ändras product1.Stock när product2.Stock ändras?
        Console.WriteLine("Svar 3: Den är en reference till ett objekt på heap och därför ändras då de pekar på samma objekt.");

        // Fråga 4:
        // Är Product en value type eller reference type?
        Console.WriteLine("Svar 4: Klasser är en reference type.");

        // Fråga 5:
        // Vad ligger på heapen i Product-exemplet?
        Console.WriteLine("Svar 5: En product, product1 och product2 pekar på samma objekt.");

        // Fråga 6:
        // Vad innebär det att två variabler kan peka på samma objekt?
        Console.WriteLine("Svar 6: Deras referenser innehåller samma minnesaddress. T.ex. att skriva ner sin husaddress på typ olika papper. Om huset ändras så ändras ju det oavsett var addressen är nerskriven.");

        // Fråga 7:
        // Vad är skillnaden mellan stacken i minnet och Stack<T> som datastruktur?
        Console.WriteLine("Svar 7: En stack som datastruktur kan ändras i storlek dynamiskt medans en stack i minnet har en strikt storlek 1 MB. En stack som datastruktur håller även data för programmet medan Memory stack håller methodcalls, och local variables etc..");
    }

    #endregion

    #region ExtraUppgifter


    // ============================================================
    // DEL 9 - REKURSION OCH ITERATION EXTRA om tid finns
    // ============================================================

    static void RecursionLab()
    {
        Console.WriteLine("=== Rekursion och iteration ===");

        Console.Write("Ange n: ");

        if (!int.TryParse(ReadLine, out int n))
        {
            Console.WriteLine("Du måste skriva ett heltal.");
            return;
        }

        if (n <= 0)
        {
            Console.WriteLine("n måste vara större än 0.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"RecursiveOdd({n}) = {RecursiveOdd(n)}");

        // 
        // När du har implementerat metoderna nedan kan du avkommentera raderna.

        Console.WriteLine($"RecursiveEven({n}) = {RecursiveEven(n)}");
        Console.WriteLine($"IterativeEven({n}) = {IterativeEven(n)}");
        Console.WriteLine($"FactorialRecursive({n}) = {FactorialRecursive(n)}");
        Console.WriteLine($"SumRecursive({n}) = {SumRecursive(n)}");
        Console.WriteLine($"SumIterative({n}) = {SumIterative(n)}");
        Console.WriteLine($"FibonacciRecursive({n}) = {FibonacciRecursive(n)}");
        Console.WriteLine($"FibonacciIterative({n}) = {FibonacciIterative(n)}");

        Console.WriteLine();
        Console.WriteLine("Trace av rekursion:");
        RecursiveOddWithTrace(n);

        Console.WriteLine();
        Console.WriteLine("Trace med indrag (visar rekursionsdjup):");
        RecursiveOddWithDepth(n, 0);

        // Fråga 1:
        // Vad är ett basfall?
        Console.WriteLine("Svar 1: Det är ett värde där vi vill sluta det rekursiva beteendet och istället returnera ett värde. T.ex. 1 eller 0.");

        // Fråga 2:
        // Varför måste en rekursiv metod ha ett basfall?
        Console.WriteLine("Svar 2: Annars kommer den inte ta slut tills programmet troligtvis kraschar.");

        // Fråga 3:
        // Vad händer på stacken när en metod anropar sig själv?
        Console.WriteLine("Svar 3: Den pushar en till stack frame på stacken för varje call.");

        // Fråga 4:
        // Vilken version är mest minnesvänlig: rekursion eller iteration? Varför?
        Console.WriteLine("Svar 4: Iteration, då den endast använder sig av 3 ints för värden medans den rekursiva skapar nya stack frames på stacken för varje anrop samtidigt som den måste hålla koll på alla värden från tidigare anrop. ");
    }

    static int RecursiveOdd(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentException("n måste vara större än 0.");
        }

        if (n == 1)
        {
            return 1;
        }

        return RecursiveOdd(n - 1) + 2;
    }

    static int RecursiveEven(int n)
    {
        // 
        // Om n <= 0, kasta ArgumentException med meddelandet "n måste vara större än 0."
        // Om n == 1, returnera 2.
        // Annars returnera RecursiveEven(n - 1) + 2.
        //
        // Exempel:
        // RecursiveEven(1) = 2
        // RecursiveEven(2) = 4
        // RecursiveEven(3) = 6
        if (n <= 0) throw new ArgumentException("n måste vara större än 0.");
        if (n == 1) return 2;

        return RecursiveEven(n - 1) + 2;
    }

    static int IterativeEven(int n)
    {
        // 
        // Om n <= 0, kasta ArgumentException.
        // Använd en for-loop för att räkna fram det n:te jämna talet.
        //
        // Exempel:
        // IterativeEven(1) = 2
        // IterativeEven(2) = 4
        // IterativeEven(3) = 6
        if (n <= 0) throw new ArgumentException("n måste vara större än 0.");
        int even = 0;
        for (int i = 0; i < n; i++)
        {
            even += 2;
        }
        return even;
    }

    static int FactorialRecursive(int n)
    {
        // 
        // Fakultet:
        // 5! = 5 * 4 * 3 * 2 * 1 = 120
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0 eller n == 1, returnera 1.
        // Annars returnera n * FactorialRecursive(n - 1).
        if (n <= 0) throw new ArgumentException("n måste vara större än 0.");
        if (n == 1 || n == 0) return 1;
        return n * FactorialRecursive(n - 1);
    }

    static int SumRecursive(int n)
    {
        // 
        // Summera alla tal från 1 till n med rekursion.
        //
        // SumRecursive(5)
        // = 5 + 4 + 3 + 2 + 1
        // = 15
        if (n == 0) return 0;
        if (n == 1) return 1;
        return n + SumRecursive(n - 1);
    }

    static int SumIterative(int n)
    {
        // 
        // Summera alla tal från 1 till n med en loop.
        int sum = 0;
        for (int i = n; i > 0; i--)
        {
            sum += i;
        }
        return sum;
    }

    static int FibonacciRecursive(int n)
    {
        // 
        // Fibonacci:
        // 0, 1, 1, 2, 3, 5, 8, 13 ...
        //
        // Om n < 0, kasta ArgumentException.
        // Om n == 0, returnera 0.
        // Om n == 1, returnera 1.
        // Annars returnera FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2).
        if (n < 0) throw new ArgumentException("n måste vara större än 0.");
        if (n == 0) return 0;
        if (n == 1) return 1;
        return FibonacciRecursive(n - 1) + FibonacciRecursive(n - 2);
    }

    static int FibonacciIterative(int n)
    {
        // 
        // Implementera Fibonacci med loop.
        // Denna version ska vara mer minnesvänlig än den rekursiva.
        int second = 1;
        int first = 0;
        for (int i = 1; i < n; i++)
        {
            int curr = first + second;
            first = second;
            second = curr;
        }
        return second;
    }

    static int RecursiveOddWithTrace(int n)
    {
        Console.WriteLine($"Anropar RecursiveOddWithTrace({n})");

        if (n == 1)
        {
            Console.WriteLine("Basfall nått. Returnerar 1.");
            return 1;
        }

        int result = RecursiveOddWithTrace(n - 1) + 2;

        Console.WriteLine($"RecursiveOddWithTrace({n}) returnerar {result}");

        return result;
    }

    static int RecursiveOddWithDepth(int n, int depth)
    {
        string indentation = new string(' ', depth * 2);

        Console.WriteLine($"{indentation}RecursiveOddWithDepth({n})");

        //
        // Lägg till basfall: om n == 1, skriv ut med indrag att basfallet nåtts och returnera 1.
        // Annars: anropa RecursiveOddWithDepth(n - 1, depth + 1) rekursivt.
        // Spara resultatet, skriv ut med indrag vad metoden returnerar, och returnera resultatet.
        // Jämför utskriften med RecursiveOddWithTrace — vad tillför indraget?
        //Tydlig callstack.
        if (n == 1)
        {
            Console.WriteLine("\t Basfall nått. Returnerar 1.");
            return 1;
        }
        int res = RecursiveOddWithDepth(n - 1, depth + 1);
        Console.WriteLine($"{indentation} {res}");
        return res;
    }

    // ============================================================
    // DEL 10 - FILHANTERING, EXTRA
    // ============================================================

    static void SaveLogToFile()
    {
        // 
        // Kontrollera om logMessages är tom — skriv meddelande om den är det.
        // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
        // Skriv ut hur många rader som sparades och var filen finns.
        //
        // Tips:
        // File.WriteAllLines("logg.txt", logMessages);
        // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");
        
        if (logMessages.Count == 0)
        {
            Console.WriteLine("Inga loggmeddelanden finns.");
            return;
        }
        //string path2 = Environment.CurrentDirectory;
        string path = @"..\..\..\loggData\";
        string filename = "logg.txt";
        string fullPath = $"{path}{filename}";
        
        bool fileExists = File.Exists(fullPath);
        if (fileExists)
        {
            File.WriteAllLines(fullPath,logMessages);
        } else
        {
            if (!Directory.Exists(path))
            {
                File.AppendAllLines(fullPath, logMessages);
                logMessages.Add("Created logg directory");
            }
        }
        Console.WriteLine($"{logMessages.Count} lines saved to {fullPath} i.e. Template_Task_3/LoggData/logg.txt");
        
        
    }

    #endregion
}
