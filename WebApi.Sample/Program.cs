using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Hybrid;
using Npgsql;
using Scalar.AspNetCore;
using WebApi.Sample.Init;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.AddServiceDefaults(); // Aspire telemetry, logging, and configuration defaults
builder.AddNpgsqlDataSource(connectionName: "postgresdb");
builder.AddRedisDistributedCache(connectionName: "redis");
builder.Services.AddHybridCache();
builder.Services.AddLogging();
builder.Services.AddSingleton<DataBaseInitialization>();

var app = builder.Build();

await app.Services.GetRequiredService<DataBaseInitialization>()
    .InitializeAsync(app.Lifetime.ApplicationStopping);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapGet("/customers", async ([FromServices] NpgsqlDataSource db) =>
{
    var command = db.CreateCommand("SELECT * FROM customers");
    var customers = new List<Customer>();

    await using var reader = await command.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        customers.Add(new Customer
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1)
        });
    }

    return Results.Ok(customers);
});

app.MapGet("/customers/{id}", async (int id,
    [FromServices] NpgsqlDataSource db,
    [FromServices] HybridCache cache) =>
{
    var cacheKey = $"customer_{id}";
    var cachedCustomer = await cache.GetOrCreateAsync(cacheKey, async cancel =>
    {
        var command = db.CreateCommand("SELECT * FROM customers WHERE Id = @id");
        command.Parameters.AddWithValue("id", id);

        await using var reader = await command.ExecuteReaderAsync(cancel);
        if (await reader.ReadAsync(cancel))
        {
            return new Customer
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1)
            };
        }

        return null;
    });

    if (cachedCustomer != null)
    {
        return Results.Ok(cachedCustomer);
    }

    return Results.NotFound();
});

app.MapPost("/customers", async (Customer customer, NpgsqlDataSource db) =>
{
    var command = db.CreateCommand("INSERT INTO customers (name) VALUES (@name) RETURNING Id");
    command.Parameters.AddWithValue("name", customer.Name);

    var id = (int?)await command.ExecuteScalarAsync();
    if (id == null)
    {
        return Results.Problem("Failed to create customer.");
    }

    customer.Id = id.Value;

    return Results.Created($"/customers/{id}", customer);
});

app.Run();


class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
}

