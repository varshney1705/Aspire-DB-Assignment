using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Service Defaults
builder.AddServiceDefaults();

// 2. Swagger Setup (Standard .NET 8 way)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Database Integration (PostgreSQL)
builder.AddNpgsqlDbContext<MyDbContext>("catalogdb");

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Swagger UI check
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 4. API Endpoints
// Get items from DB
app.MapGet("/items", async (MyDbContext db) => 
    await db.Items.ToListAsync());

// Post new item to DB
app.MapPost("/items", async (Item item, MyDbContext db) => {
    db.Items.Add(item);
    await db.SaveChangesAsync();
    return Results.Created($"/items/{item.Id}", item);
});

app.MapGet("/", () => "API is running. Check /swagger for DB testing.");

app.MapDefaultEndpoints();
app.Run();

// 5. Simple Models
public class Item 
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class MyDbContext(DbContextOptions<MyDbContext> options) : DbContext(options) 
{
    public DbSet<Item> Items => Set<Item>();
}