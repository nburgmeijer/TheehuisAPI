using Dapper;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.Sqlite;
using Microsoft.OpenApi;
using Scalar.AspNetCore;
using test_api_theehuis.Authentication;

var builder = WebApplication.CreateBuilder(args);

if (string.IsNullOrWhiteSpace(builder.Configuration["Authentication:BearerToken"]))
{
    throw new InvalidOperationException("Set Authentication__BearerToken before starting the API.");
}

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddAuthentication("Bearer")
    .AddScheme<AuthenticationSchemeOptions, StaticBearerAuthenticationHandler>("Bearer", _ => { });
builder.Services.AddAuthorization();
var connectionString = new SqliteConnectionStringBuilder(
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? $"Data Source={Path.Combine(builder.Environment.ContentRootPath, "theehuis.db")}")
{
    ForeignKeys = true
}.ToString();
builder.Services.AddScoped<SqliteConnection>(_ => new SqliteConnection(connectionString));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi(options => options.AddDocumentTransformer((document, context, cancellationToken) =>
{
    // Keep Scalar on the browser's origin when HTTPS terminates at the reverse proxy.
    document.Servers = [new OpenApiServer { Url = "/" }];
    document.Components ??= new OpenApiComponents();
    document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
    document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Shared test token, configured when deploying the API."
    };
    document.Security = [new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    }];
    return Task.CompletedTask;
}).AddOperationTransformer((operation, context, cancellationToken) =>
{
    if (context.Description.ActionDescriptor.EndpointMetadata.OfType<IAllowAnonymous>().Any())
        operation.Security = [];

    return Task.CompletedTask;
}));

var app = builder.Build();

// Keep the interactive documentation available on the deployed test API.
app.MapOpenApi();
app.MapScalarApiReference("/api/scalar/");

app.UseHttpsRedirection();

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers().RequireAuthorization();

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
