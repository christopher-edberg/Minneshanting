namespace Template_Task_3.Logging
{
    public static class Log
    {
        // ============================================================
        // DEL 4 - LIST
        // ============================================================

        public static void PrintLog()//List<string> logMessages)
        {
            Console.WriteLine("=== Logg ===");

            //
            // Om logMessages är tom, skriv "Inga loggmeddelanden finns."
            // Annars: loopa igenom logMessages och skriv ut varje meddelande.

            if (Variables.logMessages.Count == 0) Console.WriteLine("Inga loggmeddelanden finns.");
            else
            {
                foreach (var log in Variables.logMessages) Console.WriteLine(log);
            }

            // Fråga:
            // Varför passar List bra för loggmeddelanden?
            Console.WriteLine("Svar: För de lagras i ordning samt listan kan växa dynamiskt.");
        }

        

       

        // ============================================================
        // DEL 10 - FILHANTERING, EXTRA
        // ============================================================

        public static void SaveLogToFile(/*List<string> logMessages*/)
        {
            // 
            // Kontrollera om logMessages är tom — skriv meddelande om den är det.
            // Annars: spara alla loggmeddelanden till en fil som heter "logg.txt".
            // Skriv ut hur många rader som sparades och var filen finns.
            //
            // Tips:
            // File.WriteAllLines("logg.txt", logMessages);
            // Console.WriteLine($"Sparade {logMessages.Count} rader till logg.txt");

            if (Variables.logMessages.Count == 0)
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
                File.WriteAllLines(fullPath, Variables.logMessages);
            }
            else
            {
                Variables.logMessages.Add("Created logg file.");
                File.WriteAllLines(fullPath, Variables.logMessages);
                
                
            }
            Console.WriteLine($"{Variables.logMessages.Count} lines saved to {fullPath} i.e. Template_Task_3/LoggData/logg.txt");


        }
    }
}