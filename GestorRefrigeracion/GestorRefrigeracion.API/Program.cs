using Microsoft.EntityFrameworkCore;
using GestorRefrigeracion.Datos.Contexto;
using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Negocio.Servicios;
using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Negocio.Servicios;
using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Negocio.Servicios;
using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Negocio.Servicios;
using GestorRefrigeracion.Datos.Repositorios;
using GestorRefrigeracion.Negocio.Servicios;

var builder = WebApplication.CreateBuilder(args);


// Configuración de la conexión a SQL Server
builder.Services.AddDbContext<AplicacionDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexionSQL")
    )
);

builder.Services.AddScoped<VisitaRepository>();
builder.Services.AddScoped<VisitaService>();

builder.Services.AddScoped<ServicioRepository>();
builder.Services.AddScoped<ServicioService>();

builder.Services.AddScoped<EquipoRepository>();
builder.Services.AddScoped<EquipoService>();

builder.Services.AddScoped<TecnicoRepository>();
builder.Services.AddScoped<TecnicoService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Inyección de dependencias
builder.Services.AddScoped<ClienteRepository>();
builder.Services.AddScoped<ClienteService>();
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors("Frontend");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseAuthorization();

app.MapControllers();

app.Run();
