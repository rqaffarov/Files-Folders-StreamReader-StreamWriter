using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Movzu5Tasks
{
    public class Task3
    {
        public static void Run()
        {
            Console.Write("Analiz ediləcək mətn faylının yolunu daxil edin: ");
            string filePath = Console.ReadLine();

            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine("Xəta: Göstərilən fayl tapılmadı!");
                    return;
                }

                int lineCount = 0;
                int wordCount = 0;
                int charCount = 0;
                string longestWord = "";
                Dictionary<string, int> wordFrequency = new Dictionary<string, int>();

                char[] separators = new char[] { ' ', '\t', ',', '.', '!', '?', ';', ':', '-', '(', ')', '"', '\'' };

                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        lineCount++;
                        charCount += line.Length;

                        string[] words = line.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                        wordCount += words.Length;

                        foreach (string rawWord in words)
                        {
                            if (rawWord.Length > longestWord.Length)
                                longestWord = rawWord;

                            string lowerWord = rawWord.ToLower();
                            if (wordFrequency.ContainsKey(lowerWord))
                                wordFrequency[lowerWord]++;
                            else
                                wordFrequency[lowerWord] = 1;
                        }
                    }
                }

                var top3Words = wordFrequency
                    .OrderByDescending(pair => pair.Value)
                    .Take(3)
                    .ToList();

                using (StreamWriter sw = new StreamWriter("hesabat.txt"))
                {
                    sw.WriteLine("=== MƏTN ANALİZ HESABATI ===");
                    sw.WriteLine($"Fayl: {filePath}");
                    sw.WriteLine($"Sətir sayı: {lineCount}");
                    sw.WriteLine($"Söz sayı: {wordCount}");
                    sw.WriteLine($"Simvol sayı: {charCount}");
                    sw.WriteLine($"Ən uzun söz: {longestWord} ({longestWord.Length} simvol)");
                    sw.WriteLine("\nƏn çox təkrarlanan 3 söz:");

                    foreach (var item in top3Words)
                    {
                        sw.WriteLine($"- {item.Key}: {item.Value} dəfə");
                    }
                }

                Console.WriteLine("Analiz tamamlandı və nəticələr 'hesabat.txt' faylına yazıldı.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xəta baş verdi: " + ex.Message);
            }
        }
    }
}