using System;
class Program
{
    static void Main()
    {
        const int PEOPLE = 18;
        const int MONTHS = 12;
        double[,] salary = new double[PEOPLE, MONTHS];
        Console.WriteLine("Введите зарплаты 18 человек за 12 месяцев:");
        for (int i = 0; i < PEOPLE; i++)
        {
            Console.WriteLine($"\nЧеловек {i + 1}:");
            for (int j = 0; j < MONTHS; j++)
            {
                Console.Write($"  Месяц {j + 1}: ");
                salary[i, j] = double.Parse(Console.ReadLine());
            }
        }
        Console.Write("\nВведите число для сравнения: ");
        double target = double.Parse(Console.ReadLine());
        double annualIncome = 0;
        for (int j = 0; j < MONTHS; j++)
        {
            annualIncome += salary[0, j];
        }
        Console.WriteLine($"\nГодовой доход первого человека: {annualIncome:F2}");
        Console.WriteLine($"Заданное число: {target}");
        Console.WriteLine($"Результат: {annualIncome > target}");
    }
}