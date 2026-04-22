using System;
using System.Text.RegularExpressions;
class Program
{
    static void Main()
    {
        string text = "Сегодня 15.03.2024 и завтра 16.03.2024. " +
                      "Также важная дата: 01.01.2025. " +
                      "Неверные форматы: 32.13.2024 и 99.99.9999.";

        Console.WriteLine("Исходный текст:");
        Console.WriteLine(text);
        Console.WriteLine();
        string pattern = @"\b\d{2}\.\d{2}\.\d{4}\b";
        MatchCollection matches = Regex.Matches(text, pattern);
        Console.WriteLine("Найденные даты:");
        foreach (Match match in matches)
        {
            Console.WriteLine($"  {match.Value} (позиция: {match.Index})");
        }
        Console.WriteLine($"\nВсего найдено дат: {matches.Count}");
    }
}