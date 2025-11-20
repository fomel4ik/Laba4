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
                { "adjustBrightness", ImageFilters.ApplyAdjustBrightness }
            };

            string inputPath;
            string outputPath;
            string filterName;
            Image inputImage;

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
            inputPath = args[0];
            outputPath = args[1];
            filterName = args[2];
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
