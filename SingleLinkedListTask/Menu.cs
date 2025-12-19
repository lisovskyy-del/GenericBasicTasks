namespace MainProgram.SingleLinkedListTask;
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
        var linkedList = new LinkedList<T>();

        while (true)
        {
            Console.WriteLine("\n1. Insert");
            Console.WriteLine("2. Delete");
            Console.WriteLine("3. Display");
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
                    Console.WriteLine("\n1. Insert at the start");
                    Console.WriteLine("2. Insert at the end");
                    Console.WriteLine("3. Insert between");
                    Console.WriteLine("0. Exit");
                    Console.Write("Your choice: ");
                    string? insertInput = Console.ReadLine();

                    if (int.TryParse(insertInput, out int insertChoice))
                    {
                        if (insertChoice == 0)
                        {
                            Console.WriteLine("\nExitting...");
                            break;
                        }
                        else if (insertChoice == 1)
                        {
                            T value = ReadValue<T>("\nEnter a value: ");
                            linkedList.InsertAtTheStart(value);
                        }
                        else if (insertChoice == 2)
                        {
                            T value = ReadValue<T>("\nEnter a value: ");
                            linkedList.InsertAtTheEnd(value);
                        }
                        else if (insertChoice == 3)
                        {
                            T value = ReadValue<T>("\nEnter a value: ");
                            T start = ReadValue<T>("\nEnter a start value: ");
                            T end = ReadValue<T>("\nEnter an end value: ");
                            linkedList.InsertBetween(value, start, end);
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
                else if (userChoice == 2)
                {
                    Console.WriteLine("\n1. Delete from the start");
                    Console.WriteLine("2. Delete from the end");
                    Console.WriteLine("3. Delete between");
                    Console.WriteLine("0. Exit");
                    Console.Write("Your choice: ");
                    string? deleteInput = Console.ReadLine();

                    if (int.TryParse(deleteInput, out int deleteChoice))
                    {
                        if (deleteChoice == 0)
                        {
                            Console.WriteLine("\nExitting...");
                            break;
                        }
                        else if (deleteChoice == 1)
                        {
                            linkedList.RemoveAtStart();
                        }
                        else if (deleteChoice == 2)
                        {
                            linkedList.RemoveAtEnd();
                        }
                        else if (deleteChoice == 3)
                        {
                            T start = ReadValue<T>("\nEnter a start value: ");
                            T end = ReadValue<T>("\nEnter an end value: ");
                            linkedList.RemoveBetween(start, end);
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
                else if (userChoice == 3)
                {
                    linkedList.Display();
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
