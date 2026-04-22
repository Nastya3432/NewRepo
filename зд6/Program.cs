using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите строку: ");
        string input = Console.ReadLine();
        if (string.IsNullOrEmpty(input))
        {
            Console.WriteLine("Строка пуста");
            return;
        }
        char maxChar = input[0];
        int maxLength = 1;
        int currentLength = 1;
        for (int i = 1; i < input.Length; i++)
        {
            if (input[i] == input[i - 1])
            {
                currentLength++;
            }
            else
            {
                currentLength = 1;
            }
            if (currentLength > maxLength)
            {
                maxLength = currentLength;
                maxChar = input[i];
            }
        }
        Console.WriteLine($"\nСамая длинная последовательность:");
        Console.WriteLine($"Символ: '{maxChar}'");
        Console.WriteLine($"Длина: {maxLength}");
        Console.WriteLine($"Последовательность: {new string(maxChar, maxLength)}");
    }
}