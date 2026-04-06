using Microsoft.EntityFrameworkCore;
using BooksApi.Data;
using BooksApi.Services;
using BooksApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// --- Service Registration (Dependency Injection - Module 2) ---
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("BooksDb"));
builder.Services.AddScoped<IBookService, BookService>();

// Swagger / OpenAPI (Module 4)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Logging (Module 2)
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// --- Middleware Pipeline (Module 4) ---

// Global error handling middleware
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = 500;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(
            "{\"message\": \"An unexpected error occurred.\"}");
    });
});

// Custom middleware (Module 4)
app.UseRequestLogging();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
