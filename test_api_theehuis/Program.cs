using Dapper;
using Microsoft.Data.Sqlite;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
var connectionString = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? $"Data Source={Path.Combine(builder.Environment.ContentRootPath, "theehuis.db")}")
{
    ForeignKeys = true
}.ToString();
builder.Services.AddScoped<SqliteConnection>(_ => new SqliteConnection(connectionString));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/api/scalar/");
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

DatabaseCreationAndSeeding();

app.Run();

void DatabaseCreationAndSeeding()
{
    using (var connection = new SqliteConnection(connectionString))
    {
        connection.Open();
        connection.Execute(
            File.ReadAllText(Path.Combine(builder.Environment.ContentRootPath, "database.sql")),            new
            {
                AdminPasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                UserPasswordHash = BCrypt.Net.BCrypt.HashPassword("User123!")
            });
    }
}
