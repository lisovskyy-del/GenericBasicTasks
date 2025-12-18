namespace MainProgram.CircularQueueTask;

class Menu<T>
{
    static T ReadValue<T>(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            try
            {
                return (T)Convert.ChangeType(input, typeof(T));
            }
            catch
            {
                Console.WriteLine("Invalid input, try again.");
            }
        }
    }

    public static void Run()
    {
        var queue = new Queue<T>(7);

        while (true)
        {
            Console.WriteLine($"\nCurrent size: {queue._count}");
            Console.WriteLine("\n1. Insert");
            Console.WriteLine("2. Return value");
            Console.WriteLine("0. Exit");
            Console.Write("Choice: ");

            string? choice = Console.ReadLine();

            if (int.TryParse(choice, out int userChoice))
            {
                if (userChoice == 0)
                {
                    Console.WriteLine("\nExitting...");
                    break;
                }
                else if (userChoice == 1)
                {
                    T value = ReadValue<T>("\nEnter a value: ");

                    queue.Add(value);

                    Console.WriteLine("\nAdded.");
                }
                else if (userChoice == 2)
                {
                    Console.WriteLine($"\nValue: {queue.ReturnValue()}");
                }
                else
                {
                    Console.WriteLine("\nInvalid choice! Enter a number between 0-2!");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input! Enter a number!");
            }
        }
    }
}
