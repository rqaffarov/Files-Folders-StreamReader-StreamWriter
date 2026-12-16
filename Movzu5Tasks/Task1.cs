using System;
using System.IO;

namespace Movzu5Tasks
{
    public class Task1
    {
        public static void Run()
        {
            string filePath = "qeydler.txt";

            while (true)
            {
                Console.WriteLine("\n--- QEYDLƏR DƏFTƏRİ ---");
                Console.WriteLine("1) Yeni qeyd");
                Console.WriteLine("2) Bütün qeydlər");
                Console.WriteLine("3) Qeyd axtar (açar söz ilə)");
                Console.WriteLine("4) Bütün qeydləri sil");
                Console.WriteLine("5) Çıxış");
                Console.Write("Seçiminiz: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("Qeyd mətnini yazın: ");
                    string note = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(note))
                    {
                        Console.WriteLine("Boş qeyd əlavə edilə bilməz!");
                        continue;
                    }

                    try
                    {
                        using (StreamWriter sw = new StreamWriter(filePath, true))
                        {
                            sw.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {note}");
                        }
                        Console.WriteLine("Qeyd əlavə edildi.");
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
                            Console.WriteLine("Hələ heç bir qeyd yoxdur.");
                            continue;
                        }

                        Console.WriteLine("\n--- Bütün Qeydlər ---");
                        using (StreamReader sr = new StreamReader(filePath))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                Console.WriteLine(line);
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
                    Console.Write("Axtarış üçün açar söz: ");
                    string keyword = Console.ReadLine();

                    try
                    {
                        if (!File.Exists(filePath))
                        {
                            Console.WriteLine("Fayl tapılmadı.");
                            continue;
                        }

                        bool found = false;
                        using (StreamReader sr = new StreamReader(filePath))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                if (line.ToLower().Contains(keyword.ToLower()))
                                {
                                    Console.WriteLine(line);
                                    found = true;
                                }
                            }
                        }

                        if (!found)
                            Console.WriteLine("Uyğun qeyd tapılmadı.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Axtarış xətası: " + ex.Message);
                    }
                }
                else if (choice == "4")
                {
                    try
                    {
                        if (!File.Exists(filePath))
                        {
                            Console.WriteLine("Silinəcək fayl mövcud deyil.");
                            continue;
                        }

                        Console.Write("Bütün qeydləri silmək istədiyinizə əminsiniz? (y/n): ");
                        string confirm = Console.ReadLine();

                        if (confirm != null && confirm.Trim().ToLower() == "y")
                        {
                            File.Delete(filePath);
                            Console.WriteLine("Bütün qeydlər silindi.");
                        }
                        else
                        {
                            Console.WriteLine("Silmə ləğv edildi.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Silmə xətası: " + ex.Message);
                    }
                }
                else if (choice == "5")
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