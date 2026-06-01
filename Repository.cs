using System.Collections.Generic;
using System.Linq;

namespace Lab4;

public class Repository<T> : IStorage<T>
    where T : Device
{
    private List<T> items = new();

    public void Add(T item)
    {
        items.Add(item);
    }

    public List<T> GetAll()
    {
        return items;
    }

    public List<T> Filter(DeviceFilter filter)
    {
        return items
            .Where(item => filter(item))
            .ToList();
    }
}
