using System.Collections.Generic;

namespace Lab4;

public interface IStorage<T>
{
    void Add(T item);

    List<T> GetAll();
}
