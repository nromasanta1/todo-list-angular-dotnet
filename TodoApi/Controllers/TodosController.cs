using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodosController : ControllerBase
{
    private readonly ITodoService _service;

    public TodosController(ITodoService service)
    {
        _service = service;
    }

    // GET /api/todos
    [HttpGet]
    public ActionResult<IEnumerable<Todo>> GetAll()
    {
        var items = _service.GetAll();
        return Ok(items);
    }

    public record AddTodoRequest(string Title);

    // POST /api/todos
    [HttpPost]
    public ActionResult<Todo> Add(AddTodoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            return BadRequest("Title cannot be empty.");

        var created = _service.Add(request.Title.Trim());
        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }

    // DELETE /api/todos/{id}
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var ok = _service.Delete(id);
        return ok ? NoContent() : NotFound();
    }
}
