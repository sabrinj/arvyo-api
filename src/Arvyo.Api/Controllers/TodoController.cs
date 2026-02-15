using Microsoft.AspNetCore.Mvc;
using Arvyo.Api.Data;
using Arvyo.Api.Models;

namespace Arvyo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly TodoStore _store;

    public TodoController(TodoStore store)
    {
        _store = store;
    }

    [HttpGet]
    public IEnumerable<TodoItem> Get() => _store.Items;

    [HttpPost]
    public TodoItem Post(TodoItem item)
    {
        item.Id = _store.Items.Count + 1;
        _store.Items.Add(item);
        return item;
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var item = _store.Items.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();
        _store.Items.Remove(item);
        return Ok();
    }
}
