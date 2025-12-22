using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Cinema.Common;

/// <summary>
/// Thread-safe асинхронний CRUD сервіс з підтримкою пагінації, серіалізації у файл та IEnumerable.
/// </summary>
public sealed class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class, IEntity
{
    private readonly ConcurrentDictionary<Guid, T> _items = new();
    private readonly ReaderWriterLockSlim _rwLock = new(LockRecursionPolicy.NoRecursion);

    // Синхронізація для операцій з файлом (щоб 2 потоки не писали одночасно)
    private readonly SemaphoreSlim _fileSemaphore = new(1, 1);

    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public CrudServiceAsync(string filePath)
    {
        FilePath = filePath;
    }

    public string FilePath { get; }

    /// <summary>
    /// Завантаження з файлу (не входить в інтерфейс, але потрібне для зручності).
    /// </summary>
    public async Task<bool> LoadAsync()
    {
        if (!File.Exists(FilePath))
            return false;

        await _fileSemaphore.WaitAsync();
        try
        {
            string json = await File.ReadAllTextAsync(FilePath);
            var list = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();

            _rwLock.EnterWriteLock();
            try
            {
                _items.Clear();
                foreach (var item in list)
                    _items[item.Id] = item;
            }
            finally
            {
                _rwLock.ExitWriteLock();
            }

            return true;
        }
        finally
        {
            _fileSemaphore.Release();
        }
    }

    public Task<bool> CreateAsync(T element)
    {
        // lock приклад (п.4). Тут він "поверх" thread-safe колекції — демонстраційно.
        lock (_items)
        {
            return Task.FromResult(_items.TryAdd(element.Id, element));
        }
    }

    public Task<T> ReadAsync(Guid id)
    {
        _rwLock.EnterReadLock();
        try
        {
            if (_items.TryGetValue(id, out var item))
                return Task.FromResult(item);

            throw new KeyNotFoundException($"Елемент з Id={id} не знайдено.");
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }

    public Task<IEnumerable<T>> ReadAllAsync()
    {
        _rwLock.EnterReadLock();
        try
        {
            // Snapshot, щоб не зламати ітерацію при паралельних змінах
            return Task.FromResult<IEnumerable<T>>(_items.Values.ToList());
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }

    public Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        if (page < 1) page = 1;
        if (amount < 1) amount = 1;

        _rwLock.EnterReadLock();
        try
        {
            var result = _items.Values
                .OrderBy(x => x.Id)
                .Skip((page - 1) * amount)
                .Take(amount)
                .ToList();

            return Task.FromResult<IEnumerable<T>>(result);
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }

    public Task<bool> UpdateAsync(T element)
    {
        _rwLock.EnterWriteLock();
        try
        {
            if (!_items.ContainsKey(element.Id))
                return Task.FromResult(false);

            _items[element.Id] = element;
            return Task.FromResult(true);
        }
        finally
        {
            _rwLock.ExitWriteLock();
        }
    }

    public Task<bool> RemoveAsync(T element)
    {
        _rwLock.EnterWriteLock();
        try
        {
            return Task.FromResult(_items.TryRemove(element.Id, out _));
        }
        finally
        {
            _rwLock.ExitWriteLock();
        }
    }

    public async Task<bool> SaveAsync()
    {
        // Semaphore приклад (п.4): гарантує, що файл не буде записуватись з двох потоків одночасно.
        await _fileSemaphore.WaitAsync();
        try
        {
            _rwLock.EnterReadLock();
            try
            {
                var list = _items.Values.ToList();
                string json = JsonSerializer.Serialize(list, _jsonOptions);

                Directory.CreateDirectory(Path.GetDirectoryName(FilePath) ?? ".");
                await File.WriteAllTextAsync(FilePath, json);

                return true;
            }
            finally
            {
                _rwLock.ExitReadLock();
            }
        }
        finally
        {
            _fileSemaphore.Release();
        }
    }

    // IEnumerable реалізація (вимога ЛР2, п.1)
    public IEnumerator<T> GetEnumerator()
    {
        _rwLock.EnterReadLock();
        try
        {
            return _items.Values.ToList().GetEnumerator();
        }
        finally
        {
            _rwLock.ExitReadLock();
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
