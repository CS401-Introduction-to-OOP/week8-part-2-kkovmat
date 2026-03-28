namespace Variant3;
public class DataContainer<T> where T : DataItem
{
    private readonly List<T> items = new();
    public void AddItem(T item)
    {
        items.Add(item);
    }

    public long GetTotalSize()
    {
        long totalSize = 0;
        foreach (T item in items)
        {
            totalSize += item.GetSize();
        }
        return totalSize;
    }
}