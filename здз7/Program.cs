using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите строку: ");
        string text = Console.ReadLine();

        Console.Write("Введите подстроку для поиска: ");
        string substring = Console.ReadLine();

        int index = text.IndexOf(substring);

        if (index != -1)
        {
            Console.WriteLine($"\nИндекс первого вхождения: {index}");
        }
        else
        {
            Console.WriteLine($"\nПодстрока \"{substring}\" не найдена");
        }
    }
}