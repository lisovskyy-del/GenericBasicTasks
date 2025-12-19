using System;
using System.Collections.Generic;
using System.Text;

namespace MainProgram.FindMedianTask;

class Menu
{
    private static void MedianNumbers()
    {
        Console.Write("\nEnter numbers separated by space: ");
        string? input = Console.ReadLine();

        try
        {
            var numbers = new List<int>();

            foreach (var item in input!.Split(' '))
            {
                numbers.Add(int.Parse(item));
            }

            int median = FindMedian.Median(numbers);
            Console.WriteLine($"Median: {median}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
    private static void MedianStrings()
    {
        Console.Write("\nEnter strings separated by space: ");
        string? input = Console.ReadLine();

        try
        {
            var words = new List<string>(input!.Split(' '));

            string median = FindMedian.Median(words);
            Console.WriteLine($"Median: {median}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    public static void Run()
    {
        while (true)
        {
            Console.WriteLine("\n1. Find median of numbers");
            Console.WriteLine("2. Find median of strings");
            Console.WriteLine("0. Exit");
            Console.Write("Your choice: ");

            string? input = Console.ReadLine();

            if (int.TryParse(input, out int userChoice))
            {
                if (userChoice == 0)
                {
                    Console.WriteLine("\nExitting...");
                    break;
                }
                else if (userChoice == 1)
                {
                    MedianNumbers();
                }
                else if (userChoice == 2)
                {
                    MedianStrings();
                }
                else
                {
                    Console.WriteLine("\nInvalid choice! Enter a number between 0-3!");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input! Enter a number!");
            }
        }
    }
}
