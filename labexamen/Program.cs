using System;
using System.Linq;
using LabExamen.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http;
using LabExamen.Application.Ports.Input;
using LabExamen.Application.UseCases;
using LabExamen.Application.Ports.Output;
using LabExamen.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using labexamen.Auth;
using Microsoft.OpenApi.Models;
using labexamen.Swagger;

var builder = WebApplication.CreateBuilder(args);

// Cargar JwtSettings.json (si existe)
var jwtConfigPath = Path.Combine(builder.Environment.ContentRootPath, "Auth", "JwtSettings.json");
if (File.Exists(jwtConfigPath))
{
    builder.Configuration.AddJsonFile(jwtConfigPath, optional: true, reloadOnChange: true);
}

// Obtener cadena de conexión
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    connectionString = "Server=localhost;Port=3306;Database=biblioteca;User=root;Password=;SslMode=none;";
}

// Registrar DbContext (Infrastructure)
builder.Services.AddDbContext<BibliotecaContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Registrar UseCases (Input ports) y Repositories (Output ports) en DI
builder.Services.AddScoped<IUsuarioCommands, UsuarioUseCases>();
builder.Services.AddScoped<IAutorCommands, AutorUseCases>();
builder.Services.AddScoped<ICategoriaCommands, CategoriaUseCases>();
builder.Services.AddScoped<ILibroCommands, LibroUseCases>();
builder.Services.AddScoped<IPrestamoCommands, PrestamoUseCases>();
builder.Services.AddScoped<IDevolucionCommands, DevolucionUseCases>();
builder.Services.AddScoped<IEmpleadoCommands, EmpleadoUseCases>();

builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<IAutorRepository, AutorRepository>();
builder.Services.AddScoped<ICategoriaRepository, CategoriaRepository>();
builder.Services.AddScoped<ILibroRepository, LibroRepository>();
builder.Services.AddScoped<IPrestamoRepository, PrestamoRepository>();
builder.Services.AddScoped<IDevolucionRepository, DevolucionRepository>();
builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();

// Registrar JWT
builder.Services.AddAuthentication();
builder.Services.AddJwtSetup(builder.Configuration);

// Registrar Authorization (necesario para app.UseAuthorization())
builder.Services.AddAuthorization();

// Registrar Controllers (MVC) para que los controllers sean descubiertos
builder.Services.AddControllers();

// Registrar Swagger/OpenAPI mediante helper
builder.Services.AddSwaggerSetup();

// Mantener AddOpenApi si se desea (no es obligatorio con Swashbuckle)
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwaggerSetup();

// Redirigir raíz a Swagger UI para facilidad
app.MapGet("/", () => Results.Redirect("/swagger"));

// Autenticación/Autorización
app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();

// Mapear controllers para que las rutas de los controllers estén disponibles
app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
    {
        var forecast = Enumerable.Range(1, 5).Select(index =>
                new WeatherForecast
                (
                    DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                    Random.Shared.Next(-20, 55),
                    summaries[Random.Shared.Next(summaries.Length)]
                ))
            .ToArray();
        return forecast;
    })
    .WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}