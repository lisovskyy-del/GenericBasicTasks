namespace MainProgram.FindMedianTask;

class FindMedian
{
    private static bool IsNumericType(Type type)
    {
        return type == typeof(int) ||
               type == typeof(double) ||
               type == typeof(float) ||
               type == typeof(decimal) ||
               type == typeof(long) ||
               type == typeof(short);
    }

    public static T Median<T>(IEnumerable<T> collection)
       where T : IComparable<T>
    {
        if (collection == null)
            throw new Exception("Collection doesnt exist!");

        var list = collection.ToList();

        if (list.Count == 0)
            throw new Exception("Collection is empty.");

        list.Sort();

        int count = list.Count;
        int mid = count / 2;

        if (count % 2 != 0)
            return list[mid];

        if (typeof(T) == typeof(string))
            return list[mid - 1];

        if (IsNumericType(typeof(T)))
        {
            dynamic a = list[mid - 1];
            dynamic b = list[mid];
            return (T)((a + b) / 2);
        }

        throw new Exception($"Median is not supported for type {typeof(T).Name}");
    }
}