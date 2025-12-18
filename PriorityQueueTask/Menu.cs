namespace MainProgram.PriorityQueueTask;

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
        var queue = new Queue<T>();

        while (true)
        {
            Console.WriteLine("\n1. Insert");
            Console.WriteLine("2. Extract Max");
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
                    int priority = ReadValue<int>("\nEnter priority: ");
                    T value = ReadValue<T>("\nEnter value: ");

                    queue.Insert(priority, value);

                    Console.WriteLine("\nInserted.");
                }
                else if (userChoice == 2)
                {
                    Console.WriteLine($"Max: {queue.ExtractMax()}");
                }
                else
                {
                    Console.WriteLine("\nInvalid choice! Enter a number between 0-2!");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input!");
            }
        }
    }
}
