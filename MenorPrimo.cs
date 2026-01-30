using System;

public class MenorPrimo
{
    public static bool IsPrime(int n)
    {
        if (n <= 1)
        {
            return false;
        }
        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0)
            {
                return false;
            }
        }
        return true;
    }

    public static void FindSmallestAndCheckPrime(int a, int b, int c)
    {
        int smallest = Math.Min(a, Math.Min(b, c));
        Console.WriteLine($"The smallest number is: {smallest}");

        if (IsPrime(smallest))
        {
            Console.WriteLine($"{smallest} is a prime number.");
        }
        else
        {
            Console.WriteLine($"{smallest} is not a prime number.");
        }
    }

    public static void Main(string[] args)
    {
        // Example usage with three numbers
        FindSmallestAndCheckPrime(13, 7, 29);
    }
}
