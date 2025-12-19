using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MainProgram.SingleLinkedListTask;
public class LinkedList<T>
{
    private Node<T>? _head;

    public void InsertAtTheStart(T data)
    {
        var newNode = new Node<T>
        {
            Data = data,
            Next = _head
        };

        _head = newNode;

        Console.WriteLine("\nInserted.");
    }

    public void InsertAtTheEnd(T data)
    {
        var newNode = new Node<T>
        {
            Data = data,
            Next = null
        };

        if (_head == null)
        {
            _head = newNode;
            return;
        }

        var temp = _head;

        while (temp.Next != null)
        {
            temp = temp.Next;
        }

        temp.Next = newNode;

        Console.WriteLine("\nInserted.");
    }

    public void InsertBetween(T data, T start, T end)
    {
        if (_head == null)
        {
            return;
        }

        var temp = _head;

        while (temp.Next != null)
        {
            if (Equals(temp.Data, start) &&
                Equals(temp.Next.Data, end))
            {
                var newNode = new Node<T>
                {
                    Data = data,
                    Next = temp.Next
                };

                temp.Next = newNode;

                Console.WriteLine("\nInserted.");
                return;
            }

            temp = temp.Next;
        }

        Console.WriteLine("\nPair not found.");
    }
    public void RemoveAtStart()
    {
        if (_head == null)
        {
            return;
        }

        _head = _head.Next;

        Console.WriteLine("\nRemoved from start.");
    }

    public void RemoveAtEnd()
    {
        if (_head == null)
        {
            return;
        }

        if (_head.Next == null)
        {
            _head = null;
            return;
        }

        var temp = _head;

        while (temp.Next!.Next != null)
        {
            temp = temp.Next;
        }

        temp.Next = null;

        Console.WriteLine("\nRemoved from end.");
    }

    public void RemoveBetween(T start, T end)
    {
        if (_head == null || _head.Next == null)
        {
            return;
        }

        var temp = _head;

        while (temp.Next != null && temp.Next.Next != null)
        {
            if (Equals(temp.Data, start) &&
                Equals(temp.Next.Next.Data, end))
            {
                temp.Next = temp.Next.Next;

                Console.WriteLine("\nRemoved between.");
                return;
            }

            temp = temp.Next;
        }
    }

    public void Display()
    {
        if (_head == null)
        {
            Console.WriteLine("\nList is empty.");
        }
        else
        {
            var temp = _head;
            Console.WriteLine("\nList of elements:\n");
            while (temp.Next != null)
            {
                Console.Write($"{temp.Data} -> ");
                temp = temp.Next;
            }
            Console.WriteLine($"{temp.Data} -> null");
        }
    }
}
