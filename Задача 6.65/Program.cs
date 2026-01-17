
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
        int n = int.Parse(Console.ReadLine());
        Console.Write("Введите b: ");
        int b = int.Parse(Console.ReadLine());

        int x = n, y = b;
        while (y != 0)
        {
            int t = y;
            y = x % y;
            x = t;
        }
        Console.WriteLine($"НОД({n}, {b}) = {x}");

    }
}