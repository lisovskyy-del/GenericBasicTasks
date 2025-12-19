namespace MainProgram.DoubleLinkedListTask;
public class LinkedList<T>
{
    private Node<T>? _head;

    public void InsertAtTheStart(T data)
    {
        var newNode = new Node<T>
        {
            Data = data,
            Next = _head,
            Previous = null
        };

        _head = newNode;

        Console.WriteLine("\nInserted.");
    }

    public void InsertAtTheEnd(T data)
    {
        var newNode = new Node<T>
        {
            Data = data,
            Next = null,
            Previous = _head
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

        while (temp != null && temp.Next != null)
        {
            if (Equals(temp.Data, start) &&
                Equals(temp.Next.Data, end))
            {
                var newNode = new Node<T>
                {
                    Data = data,
                    Next = temp.Next,
                    Previous = temp
                };

                temp.Next.Previous = newNode;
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

        temp.Next.Previous = null;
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
                var nodeToRemove = temp.Next;

                temp.Next = nodeToRemove.Next;
                nodeToRemove.Next!.Previous = temp;

                Console.WriteLine("\nRemoved between.");
                return;
            }

            temp = temp.Next;
        }

        Console.WriteLine("\nPair not found.");
    }

    public void Display()
    {
        if (_head == null)
        {
            Console.WriteLine("\nList is empty.");
            return;
        }

        var current = _head;

        Console.WriteLine("\nList of elements:\n");

        Console.Write("null ");
        while (current != null)
        {
            Console.Write($"<- {current.Data} -> ");
            current = current.Next;
        }
        Console.WriteLine("null");
    }
}
