using System;
using System.IO;

namespace Movzu5Tasks
{
    public class Task2
    {
        public static void Run()
        {
            Console.Write("Mənbə qovluğun yolunu daxil edin: ");
            string sourceDir = Console.ReadLine();

            Console.Write("Təyinat qovluğun yolunu daxil edin: ");
            string destDir = Console.ReadLine();

            try
            {
                if (!Directory.Exists(sourceDir))
                {
                    Console.WriteLine("Xəta: Göstərilən mənbə qovluğu mövcud deyil!");
                    return;
                }

                if (!Directory.Exists(destDir))
                {
                    Directory.CreateDirectory(destDir);
                    Console.WriteLine("Təyinat qovluğu yaradıldı.");
                }

                DirectoryInfo dirInfo = new DirectoryInfo(sourceDir);
                FileInfo[] txtFiles = dirInfo.GetFiles("*.txt");

                int copiedCount = 0;
                long totalSize = 0;
                string datePrefix = DateTime.Now.ToString("yyyy-MM-dd");

                foreach (FileInfo file in txtFiles)
                {
                    string newFileName = $"{datePrefix}_{file.Name}";
                    string destFilePath = Path.Combine(destDir, newFileName);

                    file.CopyTo(destFilePath, true);
                    copiedCount++;
                    totalSize += file.Length;
                }

                Console.WriteLine("\n--- Ehtiyat Nüsxə Nəticəsi ---");
                Console.WriteLine($"Kopyalanan .txt fayllarının sayı: {copiedCount}");
                Console.WriteLine($"Ümumi ölçü: {totalSize} bayt ({totalSize / 1024.0:F2} KB)");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xəta baş verdi: " + ex.Message);
            }
        }
    }
}