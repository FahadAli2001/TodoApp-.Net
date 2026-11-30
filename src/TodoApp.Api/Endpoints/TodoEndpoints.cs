using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Contracts;
using TodoApp.Infrastructure;

namespace TodoApp.Api.Endpoints;

public static class TodoEndpoints
{
    // Extension method jo WebApplication par saare todo routes register karti hai
    public static void MapTodoEndpoints(this WebApplication app)
    {
        // Route group banata hai taake "/todos" baar-baar na likhna pare
        var group = app.MapGroup("/todos");

        // GET /todos: saare todos ko TodoResponse mein map kar ke bhejta hai
        group.MapGet("/", async (AppDbContext db) =>
        {
            var todos = await db.Todos.ToListAsync();
            return Results.Ok(todos.Select(t => t.ToResponse()));
        });

        // GET /todos/{id}: ek todo dhoondhta hai ya 404 deta hai
        group.MapGet("/{id:int}", async (AppDbContext db, int id) =>
        {
            var todo = await db.Todos.FindAsync(id);
            return todo is null ? Results.NotFound() : Results.Ok(todo.ToResponse());
        });

        // POST /todos: input validate kar ke naya todo save aur 201 return karta hai
        group.MapPost("/", async (AppDbContext db, CreateTodoRequest request) =>
        {
            var context = new ValidationContext(request);
            var results = new List<ValidationResult>();

            if (!Validator.TryValidateObject(request, context, results, validateAllProperties: true))
            {
                return Results.BadRequest(results.Select(r => r.ErrorMessage));
            }

            var todo = new Todo
            {
                Title = request.Title.Trim(),
                IsDone = false,
                CreatedAt = DateTime.UtcNow
            };

            db.Todos.Add(todo);
            await db.SaveChangesAsync();

            var response = todo.ToResponse();
            return Results.Created($"/todos/{response.Id}", response);
        });

        // PUT /todos/{id}: maujooda todo update kar ke updated response bhejta hai
        group.MapPut("/{id:int}", async (AppDbContext db, int id, UpdateTodoRequest request) =>
        {
            var todo = await db.Todos.FindAsync(id);
            if (todo is null) return Results.NotFound();

            todo.Title = request.Title.Trim();
            todo.IsDone = request.IsDone;
            await db.SaveChangesAsync();

            return Results.Ok(todo.ToResponse());
        });

        // DELETE /todos/{id}: record delete kar ke 204 No Content bhejta hai
        group.MapDelete("/{id:int}", async (AppDbContext db, int id) =>
        {
            var todo = await db.Todos.FindAsync(id);
            if (todo is null) return Results.NotFound();

            db.Todos.Remove(todo);
            await db.SaveChangesAsync();

            return Results.NoContent();
        });
    }
}