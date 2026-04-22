using System;
using System.Text;
class Program
{
    static void Main()
    {
        StringBuilder sb = new StringBuilder("Привет мир!");

        Console.WriteLine($"Исходная строка: {sb}");
        Console.WriteLine($"Длина: {sb.Length}");
        string insertText = "красивый ";
        int middleIndex = sb.Length / 2;

        sb.Insert(middleIndex, insertText);

        Console.WriteLine($"\nПосле вставки \"{insertText}\" на позицию {middleIndex}:");
        Console.WriteLine($"Результат: {sb}");
        Console.WriteLine($"Длина: {sb.Length}");
    }
}