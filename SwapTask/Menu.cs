namespace MainProgram.SwapTask;

class Menu
{
    public static void Run()
    {
        int x = 5, y = 10;
        Console.WriteLine($"(Before swap) x: {x}, y: {y}");

        Utility.Swap<int>(ref x, ref y);
        Console.WriteLine($"(After swap) x: {x}, y: {y}");

        string a = "Hello", b = "World";
        Console.WriteLine($"(Before swap) a: {a}, b: {b}");

        Utility.Swap(ref a, ref b);
        Console.WriteLine($"(After swap) a: {a}, b: {b}");
    }
}