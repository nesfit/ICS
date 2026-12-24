namespace Examples;

#region object-stack
public class ObjectStack
{
    private readonly object[] _data = new object[100];
    private int _count;

    public void Push(object item) => _data[_count++] = item;
    public object Pop() => _data[--_count];
}
#endregion

#region generic-stack
public class SimpleStack<T>
{
    private readonly T[] _data = new T[100];
    private int _count;

    public void Push(T item) => _data[_count++] = item;
    public T Pop() => _data[--_count];
}
#endregion
