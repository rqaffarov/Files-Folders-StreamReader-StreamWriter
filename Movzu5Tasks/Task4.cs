using System;
using System.IO;

namespace Movzu5Tasks
{
    public class Task4
    {
        public static void Run()
        {
            string filePath = "telebeler.txt";

            while (true)
            {
                Console.WriteLine("\n--- TƏLƏBƏ SİYAHISI (FAYL) ---");
                Console.WriteLine("1) Tələbə əlavə et");
                Console.WriteLine("2) Hamısını göstər");
                Console.WriteLine("3) Ada görə axtar");
                Console.WriteLine("4) Çıxış");
                Console.Write("Seçiminiz: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("ID: ");
                    if (!int.TryParse(Console.ReadLine(), out int id))
                    {
                        Console.WriteLine("ID tam ədəd olmalıdır!");
                        continue;
                    }

                    Console.Write("Ad: ");
                    string name = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        Console.WriteLine("Ad boş ola bilməz!");
                        continue;
                    }

                    Console.Write("Yaş: ");
                    if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0)
                    {
                        Console.WriteLine("Yaşı düzgün daxil edin!");
                        continue;
                    }

                    try
                    {
                        using (StreamWriter sw = new StreamWriter(filePath, true))
                        {
                            sw.WriteLine($"{id};{name.Trim()};{age}");
                        }
                        Console.WriteLine("Tələbə fayla əlavə edildi.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Yazma xətası: " + ex.Message);
                    }
                }
                else if (choice == "2")
                {
                    try
                    {
                        if (!File.Exists(filePath))
                        {
                            Console.WriteLine("Tələbə faylı hələ yaradılmayıb.");
                            continue;
                        }

                        Console.WriteLine("\nID\tAd\t\tYaş");
                        Console.WriteLine("--------------------------------");
                        using (StreamReader sr = new StreamReader(filePath))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                string[] parts = line.Split(';');
                                if (parts.Length == 3)
                                {
                                    Console.WriteLine($"{parts[0]}\t{parts[1]}\t\t{parts[2]}");
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Oxuma xətası: " + ex.Message);
                    }
                }
                else if (choice == "3")
                {
                    Console.Write("Axtarılan tələbənin adı: ");
                    string searchName = Console.ReadLine();

                    try
                    {
                        if (!File.Exists(filePath))
                        {
                            Console.WriteLine("Tələbə faylı tapılmadı.");
                            continue;
                        }

                        bool found = false;
                        using (StreamReader sr = new StreamReader(filePath))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                string[] parts = line.Split(';');
                                if (parts.Length == 3 && parts[1].ToLower().Contains(searchName.ToLower()))
                                {
                                    Console.WriteLine($"ID: {parts[0]} | Ad: {parts[1]} | Yaş: {parts[2]}");
                                    found = true;
                                }
                            }
                        }

                        if (!found)
                            Console.WriteLine("Bu adda tələbə tapılmadı.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Axtarış xətası: " + ex.Message);
                    }
                }
                else if (choice == "4")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Yanlış seçim!");
                }
            }
        }
    }
}