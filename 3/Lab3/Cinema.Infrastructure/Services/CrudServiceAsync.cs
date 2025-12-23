using Cinema.Infrastructure.Repositories;

namespace Cinema.Infrastructure.Services;

public class CrudServiceAsync<T> : ICrudServiceAsync<T> where T : class
{
    private readonly IRepository<T> _repository;

    public CrudServiceAsync(IRepository<T> repository)
    {
        _repository = repository;
    }

    public async Task<bool> CreateAsync(T element)
    {
        await _repository.AddAsync(element);
        return true;
    }

    public async Task<T?> ReadAsync(Guid id)
    {
        // IRepository працює з int id,
        // тому тут або змінюєш id на int,
        // або використовуєш тільки ReadAll
        return null;
    }

    public async Task<IEnumerable<T>> ReadAllAsync()
        => await _repository.GetAllAsync();

    public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
    {
        var all = await _repository.GetAllAsync();
        return all.Skip((page - 1) * amount).Take(amount);
    }

    public async Task<bool> UpdateAsync(T element)
    {
        await _repository.UpdateAsync(element);
        return true;
    }

    public async Task<bool> RemoveAsync(T element)
    {
        await _repository.DeleteAsync(element);
        return true;
    }

    public async Task<bool> SaveAsync()
    {
        // Save вже всередині Repository
        return true;
    }
}
