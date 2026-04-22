using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите размер матрицы N (N < 10): ");
        int N = int.Parse(Console.ReadLine());
        if (N >= 10 || N <= 0)
        {
            Console.WriteLine("Ошибка: N должно быть от 1 до 9");
            return;
        }
        Console.Write("Введите нижнюю границу a: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите верхнюю границу b: ");
        int b = int.Parse(Console.ReadLine());
        if (a > b)
        {
            Console.WriteLine("Ошибка: a должно быть меньше или равно b");
            return;
        }
        Console.Write("Введите нижнюю границу C: ");
        int C = int.Parse(Console.ReadLine());
        Console.Write("Введите верхнюю границу D: ");
        int D = int.Parse(Console.ReadLine());
        if (C > D)
        {
            Console.WriteLine("Ошибка: C должно быть меньше или равно D");
            return;
        }
        int[,] matrix = new int[N, N];
        Random rand = new Random();
        Console.WriteLine("\nИсходная матрица:");
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                matrix[i, j] = rand.Next(a, b + 1);
                Console.Write($"{matrix[i, j],6}");
            }
            Console.WriteLine();
        }
        long product = 1;
        bool hasNumbersInRange = false;
        for (int i = 0; i < N; i++)
        {
            for (int j = 0; j < N; j++)
            {
                if (matrix[i, j] >= C && matrix[i, j] <= D)
                {
                    product *= matrix[i, j];
                    hasNumbersInRange = true;
                }
            }
        }
        Console.WriteLine("\n--- Результаты ---");
        if (hasNumbersInRange)
        {
            Console.WriteLine($"Произведение чисел из промежутка [{C}, {D}]: {product}");
        }
        else
        {
            Console.WriteLine($"Нет чисел в промежутке [{C}, {D}]");
        }
        Console.WriteLine("\nСуммы элементов каждого столбца:");
        for (int j = 0; j < N; j++)
        {
            int columnSum = 0;
            for (int i = 0; i < N; i++)
            {
                columnSum += matrix[i, j];
            }
            Console.WriteLine($"Столбец {j + 1}: {columnSum}");
        }
    }
}