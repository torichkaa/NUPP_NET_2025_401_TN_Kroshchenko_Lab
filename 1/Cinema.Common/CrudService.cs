using System;
using System.Collections.Generic;
using System.Linq;

namespace Cinema.Common
{
    // реалізація CRUD сервісу
    public class CrudService<T> : ICrudService<T> where T : IEntity
    {
        // вбудована колекція .NET
        private readonly List<T> _items = new();

        // створення елемента
        public void Create(T element)
        {
            _items.Add(element);
        }

        // читання по id
        public T Read(Guid id)
        {
            T? found = _items.FirstOrDefault(x => x.Id == id);

            if (found == null)
                throw new KeyNotFoundException($"Елемент з Id={id} не знайдено.");

            return found;
        }

        // читання всіх елементів
        public IEnumerable<T> ReadAll()
        {
            return _items;
        }

        // оновлення елемента
        public void Update(T element)
        {
            int index = _items.FindIndex(x => x.Id == element.Id);

            if (index == -1)
                throw new KeyNotFoundException($"Неможливо оновити: елемент з Id={element.Id} не знайдено.");

            _items[index] = element;
        }

        // видалення елемента
        public void Remove(T element)
        {
            _items.RemoveAll(x => x.Id == element.Id);
        }
    }
}
