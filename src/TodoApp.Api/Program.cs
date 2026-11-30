using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using TodoApp.Api.Endpoints;
using TodoApp.Infrastructure;

// Web app builder banata hai
var builder = WebApplication.CreateBuilder(args);

// MySQL connection string parh kar AppDbContext register karta hai
var cs = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(cs, ServerVersion.AutoDetect(cs)));

// OpenAPI 3.0 spec ke saath register karta hai
builder.Services.AddOpenApi(options => { options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_0; });

// Final app instance banata hai
var app = builder.Build();

// Development mein OpenAPI JSON aur Swagger UI on karta hai
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => { options.SwaggerEndpoint("/openapi/v1.json", "Todo API"); });
}

// Alag file mein defined saare /todos endpoints attach karta hai
app.MapTodoEndpoints();

// Server chalata hai
app.Run();