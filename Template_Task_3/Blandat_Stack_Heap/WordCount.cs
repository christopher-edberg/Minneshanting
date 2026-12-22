using System;
using System.Collections.Generic;
using System.Text;

namespace Template_Task_3.Blandat_Stack_Heap
{
    public static class WordCount
    {
        // ============================================================
        // DEL 6 - DICTIONARY SOM RÄKNARE
        // ============================================================

        public static void WordCountLab()
        {
            Console.WriteLine("=== Dictionary-labb: räkna ord ===");

            Console.WriteLine("Skriv en mening:");
            string text = Helpers.InputHelpers.ReadLine; //ReadLine;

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
    }
}
