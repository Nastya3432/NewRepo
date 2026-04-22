using System;
class Program
{
    static void Main()
    {
        int[] numbers = { 12, 5, 8, 7, 3, 10, 15, 4, 9, 6 };
        Console.WriteLine("Массив чисел: " + string.Join(", ", numbers));
        Console.Write("Порядковые номера нечётных элементов: ");
        bool found = false;
        for (int i = 0; i < numbers.Length; i++)
        {
            if (numbers[i] % 2 != 0) 
            {
                Console.Write(i + " ");
                found = true;
            }
        }
        if (!found)
        {
            Console.Write("нечётных элементов нет");
        }
        Console.WriteLine();
    }
}