using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Servicio para proteger y comprobar contraseñas.
builder.Services.AddScoped<
    IPasswordHasher<UsuarioSistemaRegistro>,
    PasswordHasher<UsuarioSistemaRegistro>>();

// Configuramos las sesiones de los usuarios.
builder.Services.AddAuthentication(
    CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.Cookie.Name = "BibliotecaTecnologica.Sesion";
        opciones.Cookie.HttpOnly = true;
        opciones.Cookie.SameSite = SameSiteMode.Strict;
        opciones.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;

        opciones.ExpireTimeSpan = TimeSpan.FromHours(8);
        opciones.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

// Obtenemos la conexión de SQL Server.
string conexion = builder.Configuration
    .GetConnectionString("BibliotecaTecnologica")
    ?? throw new InvalidOperationException(
        "Falta la conexión BibliotecaTecnologica.");

// Registramos el contexto de la base de datos.
builder.Services.AddDbContext<BibliotecaContext>(opciones =>
    opciones.UseSqlServer(conexion));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Primero identificamos al usuario y después revisamos sus permisos.
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();