using System.Collections.Concurrent;
using TodoApi.Models;

namespace TodoApi.Services;

public class InMemoryTodoService : ITodoService
{
    private readonly ConcurrentDictionary<int, Todo> _items = new();
    private int _nextId = 1;

    public IReadOnlyList<Todo> GetAll() => _items.Values
        .OrderBy(t => t.Id)
        .ToList();

    public Todo Add(string title)
    {
        var id = Interlocked.Increment(ref _nextId);
        var todo = new Todo { Id = id, Title = title };
        _items[id] = todo;
        return todo;
    }

    public bool Delete(int id) => _items.TryRemove(id, out _);
}
