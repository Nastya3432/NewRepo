using System;
class Program
{
    static void Main()
    {
        int[] numbers = new int[100];
        Random rand = new Random();
        for (int i = 0; i < 100; i++)
            numbers[i] = rand.Next(-50, 51);
        Console.WriteLine("Отрицательные числа:");
        foreach (int num in numbers)
            if (num < 0) Console.Write(num + " ");
        Console.WriteLine("\n\nОстальные числа (ноль и положительные):");
        foreach (int num in numbers)
            if (num >= 0) Console.Write(num + " ");
    }
}