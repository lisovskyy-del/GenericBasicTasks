namespace MainProgram.CircularQueueTask;

class Queue<T>
{
    public T[] _data;
    public int _head = 0;
    public int _end = 0;
    public int _count = 0;

    public Queue(int capacity)
    {
        _data = new T[capacity];
    }

    public bool IsFull()
    {
        if (_count == _data.Length)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool IsEmpty()
    {
        if (_count == 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public void Add(T item)
    {
        if (IsFull())
        {
            throw new InvalidOperationException("Queue can't be empty");
        }

        _data[_end] = item;
        _end = (_end + 1) % _data.Length;
        _count++;
    }

    public T ReturnValue()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Queue is empty");
        }

        T value = _data[_head];
        _head = (_head + 1) % _data.Length;
        _count--;

        return value;
    }
}
