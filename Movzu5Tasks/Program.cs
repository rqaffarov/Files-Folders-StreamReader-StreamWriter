using System;
using System.Text;

namespace Movzu5Tasks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== MÖVZU 5 TAPŞIRIQLARI ===");
                Console.WriteLine("1) Tapşırıq 1 — Qeydlər Dəftəri");
                Console.WriteLine("2) Tapşırıq 2 — Ehtiyat (Backup) Proqramı");
                Console.WriteLine("3) Tapşırıq 3 — Mətn Analizatoru");
                Console.WriteLine("4) Tapşırıq 4 — Tələbə Siyahısı Faylda");
                Console.WriteLine("0) Çıxış");
                Console.Write("Hansı tapşırığı yoxlamaq istəyirsiniz?: ");
                string secim = Console.ReadLine();

                if (secim == "1") Task1.Run();
                else if (secim == "2") Task2.Run();
                else if (secim == "3") Task3.Run();
                else if (secim == "4") Task4.Run();
                else if (secim == "0") break;
            }
        }
    }
}