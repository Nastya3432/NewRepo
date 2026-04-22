using System;
class Program
{
    static void Main()
    {
        Random rand = new Random();
        Console.Write("Введите количество строк: ");
        int rows = int.Parse(Console.ReadLine());
        int[][] jaggedArray = new int[rows][];
        for (int i = 0; i < rows; i++)
        {
            int cols = rand.Next(3, 8); 
            jaggedArray[i] = new int[cols];
            for (int j = 0; j < cols; j++)
            {
                jaggedArray[i][j] = rand.Next(1, 20);
            }
        }
        Console.WriteLine("\nИсходный ступенчатый массив:");
        PrintJaggedArray(jaggedArray);
        SortRowsBySumDescending(jaggedArray);
        Console.WriteLine("\nМассив после сортировки (по убыванию суммы):");
        PrintJaggedArray(jaggedArray);
    }
    static void SortRowsBySumDescending(int[][] array)
    {
        Array.Sort(array, (row1, row2) => SumRow(row2).CompareTo(SumRow(row1)));
    }
    static int SumRow(int[] row)
    {
        int sum = 0;
        foreach (int num in row)
            sum += num;
        return sum;
    }
    static void PrintJaggedArray(int[][] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            int sum = SumRow(array[i]);
            Console.Write($"Строка {i + 1,2} (сумма = {sum,3}): ");
            foreach (int num in array[i])
                Console.Write($"{num,3} ");
            Console.WriteLine();
        }
    }
}