using System.ComponentModel.DataAnnotations;
using TodoApp.Infrastructure;

namespace TodoApp.Api.Contracts;

 public record CreateTodoRequest(
    [Required(AllowEmptyStrings = false,ErrorMessage = "Title is required")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Title 3 se 100 characters ke darmiyan hona chahiye.")]
    string Title);

public record UpdateTodoRequest(string Title, bool IsDone);

 public record TodoResponse(
    int Id,
    string Title,
    bool IsDone,
    DateTime CreatedAt);

 public static class TodoMappings
{
    public static TodoResponse ToResponse(this Todo todo) =>
        new(todo.Id, todo.Title, todo.IsDone, todo.CreatedAt);
}