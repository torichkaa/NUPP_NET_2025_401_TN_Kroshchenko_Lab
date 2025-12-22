using System;
using System.Collections.Generic;

namespace Cinema.Common
{
    // інтерфейс CRUD сервісу
    public interface ICrudService<T>
    {
        // створення елемента
        void Create(T element);

        // читання по id
        T Read(Guid id);

        // читання всіх елементів
        IEnumerable<T> ReadAll();

        // оновлення елемента
        void Update(T element);

        // видалення елемента
        void Remove(T element);
    }
}
