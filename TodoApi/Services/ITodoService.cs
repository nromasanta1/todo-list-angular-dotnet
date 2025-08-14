using TodoApi.Models;

namespace TodoApi.Services;

public interface ITodoService
{
    IReadOnlyList<Todo> GetAll();
    Todo Add(string title);
    bool Delete(int id);
}
