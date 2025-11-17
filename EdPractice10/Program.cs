using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace EdPractice10
{
    class ZipExtractor
    {
        static void Main()
        {
            Console.WriteLine("Программа для работы с ZIP-архиватором");

            while (true)
            {
                Console.WriteLine("\nВыберите действие:");
                Console.WriteLine("1 - Извлечение файлов из ZIP-архива");
                Console.WriteLine("2 - Создание ZIP-архива из папки");
                Console.WriteLine("3 - Выход");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ExtractFromZip();
                        break;
                    case "2":
                        CreateZipArchive();
                        break;
                    case "3":
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
        }

        static void ExtractFromZip()
        {
            try
            {
                Console.Write("Введите путь к ZIP-архиву: ");
                string zipPath = Console.ReadLine();

                if (!File.Exists(zipPath))
                {
                    Console.WriteLine("Ошибка: Архив не найден!");
                    return;
                }

                using (ZipArchive archive = ZipFile.OpenRead(zipPath))
                {
                    if (!archive.Entries.Any())
                    {
                        Console.WriteLine("Архив пуст!");
                        return;
                    }

                    Console.WriteLine("\nСодержимое архива:");

                    long totalSize = 0;
                    int index = 1;

                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string type = entry.FullName.EndsWith("/") ? "[Папка]" : "[Файл]";
                        string size = entry.FullName.EndsWith("/") ? "" : $" ({entry.Length} байт)";

                        Console.WriteLine($"{index}. {type} {entry.FullName}{size}");

                        if (!entry.FullName.EndsWith("/"))
                        {
                            totalSize += entry.Length;
                        }

                        index++;
                    }

                    Console.WriteLine($"\nОбщий размер файлов: {totalSize} байт");

                    Console.WriteLine("\nВарианты извлечения:");
                    Console.WriteLine("1 - Извлечь все файлы");
                    Console.WriteLine("2 - Извлечь выбранный файл по номеру");
                    Console.WriteLine("3 - Извлечь файлы по расширению");
                    Console.WriteLine("4 - Вернуться в главное меню");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            ExtractAllFiles(archive);
                            break;
                        case "2":
                            ExtractSelectedFile(archive);
                            break;
                        case "3":
                            ExtractByExtension(archive);
                            break;
                        case "4":
                            return;
                        default:
                            Console.WriteLine("Неверный выбор!");
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void ExtractAllFiles(ZipArchive archive)
        {
            Console.Write("Введите путь для извлечения: ");
            string extractPath = Console.ReadLine();

            if (!Directory.Exists(extractPath))
            {
                Console.Write("Папка не существует. Создать? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    Directory.CreateDirectory(extractPath);
                }
                else
                {
                    return;
                }
            }

            int extractedCount = 0;
            int skippedCount = 0;

            foreach (ZipArchiveEntry entry in archive.Entries)
            {
                if (entry.FullName.EndsWith("/")) continue;

                string destinationPath = Path.Combine(extractPath, entry.FullName);
                string destinationDir = Path.GetDirectoryName(destinationPath);

                if (!Directory.Exists(destinationDir))
                {
                    Directory.CreateDirectory(destinationDir);
                }

                if (File.Exists(destinationPath))
                {
                    Console.Write($"Файл {entry.FullName} уже существует. Перезаписать? (y/n): ");
                    if (Console.ReadLine().ToLower() == "y")
                    {
                        entry.ExtractToFile(destinationPath, true);
                        Console.WriteLine($"Извлечен: {entry.FullName}");
                        extractedCount++;
                    }
                    else
                    {
                        Console.WriteLine($"Пропущен: {entry.FullName}");
                        skippedCount++;
                    }
                }
                else
                {
                    entry.ExtractToFile(destinationPath);
                    Console.WriteLine($"Извлечен: {entry.FullName}");
                    extractedCount++;
                }
            }

            Console.WriteLine($"\nИзвлечение завершено! Извлечено: {extractedCount}, Пропущено: {skippedCount}");
        }

        static void ExtractSelectedFile(ZipArchive archive)
        {
            Console.Write("Введите номер файла для извлечения: ");
            if (!int.TryParse(Console.ReadLine(), out int fileNumber) || fileNumber < 1 || fileNumber > archive.Entries.Count)
            {
                Console.WriteLine("Неверный номер файла!");
                return;
            }

            ZipArchiveEntry selectedEntry = archive.Entries.ElementAt(fileNumber - 1);

            if (selectedEntry.FullName.EndsWith("/"))
            {
                Console.WriteLine("Это папка, а не файл!");
                return;
            }

            Console.Write("Введите путь для извлечения: ");
            string extractPath = Console.ReadLine();

            if (!Directory.Exists(extractPath))
            {
                Console.Write("Папка не существует. Создать? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    Directory.CreateDirectory(extractPath);
                }
                else
                {
                    return;
                }
            }

            string destinationPath = Path.Combine(extractPath, selectedEntry.Name);

            if (File.Exists(destinationPath))
            {
                Console.Write($"Файл {selectedEntry.Name} уже существует. Перезаписать? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    selectedEntry.ExtractToFile(destinationPath, true);
                    Console.WriteLine($"Файл извлечен: {selectedEntry.Name}");
                }
                else
                {
                    Console.WriteLine("Извлечение отменено.");
                }
            }
            else
            {
                selectedEntry.ExtractToFile(destinationPath);
                Console.WriteLine($"Файл извлечен: {selectedEntry.Name}");
            }
        }

        static void ExtractByExtension(ZipArchive archive)
        {
            Console.Write("Введите расширение файлов (например: txt, jpg, png): ");
            string extension = Console.ReadLine().ToLower().TrimStart('.');

            var filteredEntries = archive.Entries
                .Where(entry => !entry.FullName.EndsWith("/") &&
                       Path.GetExtension(entry.Name).ToLower().TrimStart('.') == extension)
                .ToList();

            if (!filteredEntries.Any())
            {
                Console.WriteLine($"Файлы с расширением .{extension} не найдены!");
                return;
            }

            Console.WriteLine($"\nНайдено {filteredEntries.Count} файлов с расширением .{extension}:");
            foreach (var entry in filteredEntries)
            {
                Console.WriteLine($"- {entry.FullName} ({entry.Length} байт)");
            }

            Console.Write("Извлечь эти файлы? (y/n): ");
            if (Console.ReadLine().ToLower() != "y") return;

            Console.Write("Введите путь для извлечения: ");
            string extractPath = Console.ReadLine();

            if (!Directory.Exists(extractPath))
            {
                Console.Write("Папка не существует. Создать? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    Directory.CreateDirectory(extractPath);
                }
                else
                {
                    return;
                }
            }

            int extractedCount = 0;
            foreach (var entry in filteredEntries)
            {
                string destinationPath = Path.Combine(extractPath, entry.Name);

                if (File.Exists(destinationPath))
                {
                    Console.Write($"Файл {entry.Name} уже существует. Перезаписать? (y/n): ");
                    if (Console.ReadLine().ToLower() == "y")
                    {
                        entry.ExtractToFile(destinationPath, true);
                        extractedCount++;
                    }
                }
                else
                {
                    entry.ExtractToFile(destinationPath);
                    extractedCount++;
                }
            }

            Console.WriteLine($"Извлечено {extractedCount} файлов с расширением .{extension}");
        }

        static void CreateZipArchive()
        {
            try
            {
                Console.Write("Введите путь к папке для архивации: ");
                string sourcePath = Console.ReadLine();

                if (!Directory.Exists(sourcePath))
                {
                    Console.WriteLine("Папка не существует!");
                    return;
                }

                Console.Write("Введите путь для сохранения ZIP-архива: ");
                string zipPath = Console.ReadLine();

                if (File.Exists(zipPath))
                {
                    Console.Write("ZIP-архив уже существует. Перезаписать? (y/n): ");
                    if (Console.ReadLine().ToLower() != "y")
                    {
                        return;
                    }
                }

                Console.WriteLine("Создание архива...");
                ZipFile.CreateFromDirectory(sourcePath, zipPath);
                Console.WriteLine($"Архив успешно создан: {zipPath}");

                using (ZipArchive archive = ZipFile.OpenRead(zipPath))
                {
                    Console.WriteLine($"\nАрхив содержит {archive.Entries.Count} элементов:");
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string type = entry.FullName.EndsWith("/") ? "[Папка]" : "[Файл]";
                        Console.WriteLine($"{type} {entry.FullName}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании архива: {ex.Message}");
            }
        }
    }
}