using System.Globalization;

namespace MainProgram;

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\nChoose task: \n");
            Console.WriteLine("1. Swap");
            Console.WriteLine("2. Priority queue");
            Console.WriteLine("3. Circular queue");
            Console.WriteLine("4. Single Linked List");
            Console.WriteLine("5. Double Linked List");
            Console.WriteLine("6. Find median");
            Console.WriteLine("0. Exit");
            Console.Write("Your choice: ");
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int userChoice))
            {
                if (userChoice == 0)
                {
                    Console.WriteLine("\nExitting...");
                    return;
                }
                else if (userChoice == 1)
                {
                    SwapTask.Menu.Run();
                }
                else if (userChoice == 2)
                {
                    Console.WriteLine("\nChoose value type:");
                    Console.WriteLine("1. string");
                    Console.WriteLine("2. int");
                    Console.WriteLine("3. double");
                    Console.Write("Your choice: ");

                    string? typeChoice = Console.ReadLine();

                    if (int.TryParse(typeChoice, out int choice))
                    {
                        if (choice == 1)
                        {
                            PriorityQueueTask.Menu<string>.Run();
                        }
                        else if (choice == 2)
                        {
                            PriorityQueueTask.Menu<int>.Run();
                        }
                        else if (choice == 3)
                        {
                            PriorityQueueTask.Menu<double>.Run();
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid choice! Enter a number between 1-3!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid input! Enter a number!");
                    }
                }
                else if (userChoice == 3)
                {
                    Console.WriteLine("\nChoose value type:");
                    Console.WriteLine("1. string");
                    Console.WriteLine("2. int");
                    Console.WriteLine("3. double");
                    Console.Write("Your choice: ");

                    string? typeChoice = Console.ReadLine();

                    if (int.TryParse(typeChoice, out int choice))
                    {
                        if (choice == 1)
                        {
                            CircularQueueTask.Menu<string>.Run();
                        }
                        else if (choice == 2)
                        {
                            CircularQueueTask.Menu<int>.Run();
                        }
                        else if (choice == 3)
                        {
                            CircularQueueTask.Menu<double>.Run();
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid choice! Enter a number between 1-3!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid input! Enter a number!");
                    }
                }
                else if (userChoice == 4)
                {
                    Console.WriteLine("\nChoose value type:");
                    Console.WriteLine("1. string");
                    Console.WriteLine("2. int");
                    Console.WriteLine("3. double");
                    Console.Write("Your choice: ");

                    string? typeChoice = Console.ReadLine();

                    if (int.TryParse(typeChoice, out int choice))
                    {
                        if (choice == 1)
                        {
                            SingleLinkedListTask.Menu<string>.Run();
                        }
                        else if (choice == 2)
                        {
                            SingleLinkedListTask.Menu<int>.Run();
                        }
                        else if (choice == 3)
                        {
                            SingleLinkedListTask.Menu<double>.Run();
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid choice! Enter a number between 1-3!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid input! Enter a number!");
                    }
                }
                else if (userChoice == 5)
                {
                    Console.WriteLine("\nChoose value type:");
                    Console.WriteLine("1. string");
                    Console.WriteLine("2. int");
                    Console.WriteLine("3. double");
                    Console.Write("Your choice: ");

                    string? typeChoice = Console.ReadLine();

                    if (int.TryParse(typeChoice, out int choice))
                    {
                        if (choice == 1)
                        {
                            DoubleLinkedListTask.Menu<string>.Run();
                        }
                        else if (choice == 2)
                        {
                            DoubleLinkedListTask.Menu<int>.Run();
                        }
                        else if (choice == 3)
                        {
                            DoubleLinkedListTask.Menu<double>.Run();
                        }
                        else
                        {
                            Console.WriteLine("\nInvalid choice! Enter a number between 1-3!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nInvalid input! Enter a number!");
                    }
                }
                else if (userChoice == 6)
                {
                    FindMedianTask.Menu.Run();
                }
                else
                {
                    Console.WriteLine("\nInvalid choice! Enter a number between 0-6!");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input! Enter a number!");
            }
        }
    }
}