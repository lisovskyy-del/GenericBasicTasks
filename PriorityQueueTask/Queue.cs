namespace MainProgram.PriorityQueueTask;

public class Queue<T>
{

    private readonly List<Node<T>> _items = new();

    public void Insert(int priority, T value)
    {
        _items.Add(new Node<T>
        {
            Priority = priority,
            Value = value
        });
    }

    public T ExtractMax()
    {
        if (_items.Count == 0)
        {
            throw new InvalidOperationException("Queue is empty");
        }

        Node<T> max = _items[0];

        foreach (var item in _items)
        {
            if (item.Priority > max.Priority)
            {
                max = item;
            }
        }

        _items.Remove(max);
        return max.Value;
    }
}
