using System.Text;

namespace Kleverens_test;

public static class StringCompressor
{
    public static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Меню программы ===");
            Console.WriteLine("1. Сжатие строки (Компрессия)");
            Console.WriteLine("2. Распаковка строки (Декомпрессия)");
            Console.WriteLine("3. Выход");
            Console.Write("\nВыберите действие (1-3): ");

            var choice = Console.ReadLine();

            if (choice == "3") break;

            if (choice != "1" && choice != "2")
            {
                Console.WriteLine("\nОшибка: неверный выбор. Нажмите любую клавишу для повтора...");
                Console.ReadKey();
                continue;
            }

            Console.Write("\nВведите строку для обработки: ");
            var input = Console.ReadLine();
            var result = "";

            if (choice == "1")
            {
                result = Compress(input);
                Console.WriteLine($"\nРезультат компрессии: {result}");
            }
            else if (choice == "2")
            {
                result = Decompress(input);
                Console.WriteLine($"\nРезультат декомпрессии: {result}");
            }

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }
    }

    // компрессия
    public static string Compress(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var sb = new StringBuilder();
        var count = 1;

        for (int i = 1; i <= input.Length; i++)
        {
            if (i < input.Length && input[i] == input[i - 1])
            {
                count++;
            }
            else
            {
                sb.Append(input[i - 1]);
                if (count > 1)
                {
                    sb.Append(count);
                }
                count = 1;
            }
        }
        return sb.ToString();
    }

    // декомпрессия
    public static string Decompress(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var sb = new StringBuilder();
        var i = 0;

        while (i < input.Length)
        {
            var symbol = input[i];
            i++;

            var countStr = new StringBuilder();
            while (i < input.Length && char.IsDigit(input[i]))
            {
                countStr.Append(input[i]);
                i++;
            }

            if (countStr.Length > 0)
            {
                int count = int.Parse(countStr.ToString());
                sb.Append(symbol, count);
            }
            else
            {
                sb.Append(symbol);
            }
        }
        return sb.ToString();
    }
}