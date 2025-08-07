using System.Numerics;
using System.Runtime.InteropServices;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("1. Calculate the sum of all the numbers between \"n\" and \"m\".");
        Console.WriteLine();
        int n;
        int m;
        Console.WriteLine("Enter number \"n\":");
        while (!int.TryParse(Console.ReadLine(), out n))
        {
            Console.WriteLine("Invalid input, please try entering integer.");
            Console.WriteLine();
            Console.WriteLine("Enter number \"n\":");
        }

        Console.WriteLine("Enter number \"m\":");
        while (!int.TryParse(Console.ReadLine(), out m))
        {
            Console.WriteLine("Invalid input, please try entering integer.");
            Console.WriteLine();
            Console.WriteLine("Enter number \"m\":");
        }

        TotalNumbersBetween(n, m, n);

        Console.WriteLine();
        Console.WriteLine("2. Count how many times the number can be divided by 2 until it becomes odd.");
        Console.WriteLine();

        Console.WriteLine("Enter your number:");
        int num = 0;
        while (!int.TryParse(Console.ReadLine(), out num))
        {
            Console.WriteLine("Invalid input, please try entering integer.");
            Console.WriteLine();
            Console.WriteLine("Enter your number:");
        }

        CountDivisionByTwo(num);
    }

    public static void TotalNumbersBetween(int start, int end,int head, int total = 0)
    {
        if (start > end)
            return;

        total += start;
        if (start == end)
            Console.WriteLine($"Total sum of numbers between {head} - {end}: {total}");
        TotalNumbersBetween(start + 1, end, head, total);
    }

    public static void CountDivisionByTwo(int num, int count = 0)
    {
        if (num % 2 != 0)
            return;

        int c = ++count;
        int nextNum = num / 2;

        if (nextNum % 2 != 0)
            Console.WriteLine($"Total numbers of divisions: {c}");

        CountDivisionByTwo(nextNum, c);

    }
}