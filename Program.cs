using Laba4;
using System;
using System.IO;

namespace Laba4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var filters = new Dictionary<string, Filter>
            {
                { "invert", ImageFilters.Invert },
                { "grayscale", ImageFilters.Grayscale },
                { "sepia", ImageFilters.Sepia },
                { "blur", ImageFilters.BoxBlur },
                { "contrast", ImageFilters.MakeContrast }
            };

            string inputPath;
            string outputPath;
            string filterName;
            int value = 0;
            sbyte deltaR = 0;
            sbyte deltaG = 0;
            sbyte deltaB = 0;
            Image inputImage;

            // создаём делегат, ЗАШИВАЯ значение яркости
            Filter ApplyBrightness = (Image img) =>
            {
                ImageFilters.AdjustBrightness(img, value);
            };

            filters["brightness"] = ApplyBrightness;

            Filter ApplyAdjustChannels = (Image img) =>
            {
                ImageFilters.AdjustChannels(img, deltaR, deltaG, deltaB);
            };

            filters["channels"] = ApplyAdjustChannels;

            if (args.Length == 0) //интерактивный режим, если нет аргументов командной строки
            {
                Console.Write("Введите путь к исходному изображению (default=input.bmp): ");
                inputPath = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(inputPath))
                {
                    inputPath = "input.bmp"; // значение по умолчанию
                }

                Console.Write("Введите путь к изменённому изображению (default=output.bmp): ");
                outputPath = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(outputPath))
                {
                    outputPath = "output.bmp"; // значение по умолчанию
                }

                Console.WriteLine($"Загрузка изображения '{inputPath}'...");
                inputImage = new Image(inputPath);
                Console.WriteLine($"Изображение загружено. Размеры: {inputImage.Width}x{inputImage.Height}");

                Console.WriteLine("Доступные фильтры:");
                foreach (var key in filters.Keys)
                {
                    Console.WriteLine(" - " + key);
                }

                Console.Write("Введите название фильтра: ");
                filterName = Console.ReadLine().ToLower();

                if (filters.ContainsKey(filterName))
                {
                    if (filterName == "brightness") //получаем значение яркости в интерактивном режиме
                    {
                        Console.Write("Введите значение яркости (-255 до 255): ");
                        value = int.Parse(Console.ReadLine());
                    }
                    
                    if (filterName == "channels") //получаем значения каналов в интерактивном режиме
                    {
                        Console.Write("Введите изменение для канала R (-128 до 127): ");
                        deltaR = sbyte.Parse(Console.ReadLine());
                        Console.Write("Введите изменение для канала G (-128 до 127): ");
                        deltaG = sbyte.Parse(Console.ReadLine());
                        Console.Write("Введите изменение для канала B (-128 до 127): ");
                        deltaB = sbyte.Parse(Console.ReadLine());
                    }

                    ImageFilters.ApplyFilter(inputImage, filters[filterName]);
                    Console.WriteLine("Применяем фильтр...");
                    inputImage.Save(outputPath);
                    Console.WriteLine($"Фильтр '{filterName}' применен.");
                    return;
                }
                else
                {
                    Console.WriteLine($"Фильтр '{filterName}' не найден.");
                    return;
                }
            }
            if (args.Length < 3) //предупреждение и пример использования аргументов, если аргументов меньше минимума
            {
                Console.WriteLine("Вы передали мало аргументов!");
                Console.WriteLine("Использование: Laba4.exe <inputPath> <outputPath> <filterName>");
                return;
            }
            //запуск по аргументам командной строки
            //аргументы
            inputPath = args[0];
            outputPath = args[1];
            filterName = args[2];
            if (args.Length == 4 && filterName.ToLower() == "brightness")
            {
                value = int.Parse(args[3]);
            }
            if (args.Length == 6 && filterName.ToLower() == "channels")
            {
                deltaR = sbyte.Parse(args[3]);
                deltaG = sbyte.Parse(args[4]);
                deltaB = sbyte.Parse(args[5]);
            }

            inputImage = new Image(inputPath);
            if (filters.ContainsKey(filterName))
            {
                ImageFilters.ApplyFilter(inputImage, filters[filterName]);
                Console.WriteLine("Применяем фильтр...");
                inputImage.Save(outputPath);
                Console.WriteLine($"Фильтр '{filterName}' применен.");
            }
            else
            {
                Console.WriteLine($"Фильтр '{filterName}' не найден.");
            }
        }
    }
}