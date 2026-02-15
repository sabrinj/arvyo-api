using Arvyo.Api.Models;

namespace Arvyo.Api.Data;

public class TodoStore
{
    public List<TodoItem> Items { get; } = new();
}
