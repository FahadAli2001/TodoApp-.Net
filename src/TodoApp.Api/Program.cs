using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using TodoApp.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

var cs = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(cs, ServerVersion.AutoDetect(cs)));

builder.Services.AddOpenApi(options => { options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0; });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => { options.SwaggerEndpoint("/openapi/v1.json", "Todo API"); });
}

app.MapGet("/todos", async (AppDbContext db) =>
    await db.Todos.ToListAsync());

app.MapGet("/todos/{id}", async (AppDbContext db, int id) =>
{
    var todo = await db.Todos.FindAsync(id);
    return todo is null ? Results.NotFound() : Results.Ok(todo);
});

app.MapPost("/todos", async (AppDbContext db, CreateTodoRequest request) =>
{
    var todo = new Todo
    {
        Title = request.Title,
        CreatedAt = DateTime.UtcNow
    };

    db.Todos.Add(todo);
    await db.SaveChangesAsync();
    return Results.Created($"/todos/{todo.Id}", todo);
});

app.MapPut("/todos/{id}", async (AppDbContext db, int id, UpdateTodoRequest request) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    todo.Title = request.Title;
    todo.IsDone = request.IsDone;
    await db.SaveChangesAsync();

    return Results.Ok(todo);
});

app.MapDelete("/todos/{id}", async (AppDbContext db, int id) =>
{
    var todo = await db.Todos.FindAsync(id);
    if (todo is null) return Results.NotFound();

    db.Todos.Remove(todo);
    await db.SaveChangesAsync();

    return Results.NoContent();
});

app.Run();

record CreateTodoRequest(string Title);

record UpdateTodoRequest(string Title, bool IsDone);