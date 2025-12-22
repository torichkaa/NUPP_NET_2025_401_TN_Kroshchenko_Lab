using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Cinema.Common;
using Xunit;

namespace Cinema.Tests;

public class CrudServiceAsyncTests
{
    [Fact]
    public async Task Create_Read_Update_Remove_Works()
    {
        string file = Path.Combine(Path.GetTempPath(), $"crud_{Guid.NewGuid():N}.json");
        var crud = new CrudServiceAsync<Ticket>(file);

        var t = new Ticket(150, "TK-123456");
        bool created = await crud.CreateAsync(t);
        Assert.True(created);

        var read = await crud.ReadAsync(t.Id);
        Assert.Equal(t.Id, read.Id);

        t.Price = 199;
        bool updated = await crud.UpdateAsync(t);
        Assert.True(updated);

        var read2 = await crud.ReadAsync(t.Id);
        Assert.Equal(199, read2.Price);

        bool removed = await crud.RemoveAsync(t);
        Assert.True(removed);

        await Assert.ThrowsAsync<KeyNotFoundException>(() => crud.ReadAsync(t.Id));
    }

    [Fact]
    public async Task Pagination_Works()
    {
        string file = Path.Combine(Path.GetTempPath(), $"crud_{Guid.NewGuid():N}.json");
        var crud = new CrudServiceAsync<Ticket>(file);

        for (int i = 0; i < 25; i++)
            await crud.CreateAsync(Ticket.CreateNew());

        var page1 = (await crud.ReadAllAsync(1, 10)).ToList();
        var page2 = (await crud.ReadAllAsync(2, 10)).ToList();

        Assert.Equal(10, page1.Count);
        Assert.Equal(10, page2.Count);

        // Упевнимося, що сторінки різні
        Assert.NotEqual(page1.Select(x => x.Id), page2.Select(x => x.Id));
    }

    [Fact]
    public async Task Save_And_Load_Works()
    {
        string file = Path.Combine(Path.GetTempPath(), $"crud_{Guid.NewGuid():N}.json");

        var crud1 = new CrudServiceAsync<ActionMovie>(file);
        await crud1.CreateAsync(new ActionMovie("Matrix", 136, 25));
        await crud1.CreateAsync(new ActionMovie("John Wick", 101, 15));
        await crud1.SaveAsync();

        var crud2 = new CrudServiceAsync<ActionMovie>(file);
        bool loaded = await crud2.LoadAsync();
        Assert.True(loaded);

        var all = (await crud2.ReadAllAsync()).ToList();
        Assert.Equal(2, all.Count);
        Assert.Contains(all, m => m.Title.Contains("Matrix"));
    }
}
