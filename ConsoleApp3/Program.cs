using System;

class Program
{
    static void ProcessNumbers(int[] numbers, Func<int, bool> condition)
    {
        foreach (int n in numbers)
        {
            if (condition(n))
                Console.WriteLine(n);
        }
    }

    static void Main(string[] args)
    {
        int[] nums = { 5, 8, 12, 3, 19, 20 };

        Console.WriteLine("Even numbers:");
        ProcessNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("\nNumbers greater than 10:");
        ProcessNumbers(nums, n => n > 10);
    }
}
