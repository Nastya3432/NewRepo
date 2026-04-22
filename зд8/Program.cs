using System;
using System.Text;
class Program
{
    static void Main()
    {
        Console.Write("Введите строку для преобразования в snake_case: ");
        string input = Console.ReadLine();

        string result = ToSnakeCase(input);

        Console.WriteLine($"\nРезультат: {result}");
    }
    static string ToSnakeCase(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        StringBuilder result = new StringBuilder();

        for (int i = 0; i < input.Length; i++)
        {
            char c = input[i];
            if (char.IsUpper(c))
            {
                if (i > 0)
                {
                    result.Append('_');
                }
                result.Append(char.ToLower(c));
            }
            else if (char.IsWhiteSpace(c) || c == '-' || c == '.')
            {
                result.Append('_');
            }
            else
            {
                result.Append(c);
            }
        }

        return result.ToString();
    }
}