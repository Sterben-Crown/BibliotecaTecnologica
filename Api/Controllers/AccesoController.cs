using System.Security.Claims;
using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Route("api/acceso")]
    public class AccesoController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;
        private readonly IPasswordHasher<UsuarioSistemaRegistro> _hasher;

        public AccesoController(
            BibliotecaContext contexto,
            IPasswordHasher<UsuarioSistemaRegistro> hasher)
        {
            _contexto = contexto;
            _hasher = hasher;
        }

        // Revisamos usuario y contraseña.
        [HttpPost("ingresar")]
        public async Task<IActionResult> Ingresar(
            [FromBody] AccesoSolicitud solicitud)
        {
            string usuario = solicitud.NombreUsuario?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(solicitud.Contrasena))
            {
                return BadRequest("Escribe tu usuario y contraseña.");
            }

            // Buscamos la cuenta registrada en SQL Server.
            var cuenta = await _contexto.UsuariosSistema
                .FirstOrDefaultAsync(u => u.NombreUsuario == usuario);

            if (cuenta == null || !cuenta.Activo)
            {
                return Unauthorized("Usuario o contraseña incorrectos.");
            }

            // Comparamos la contraseña con el hash guardado.
            var resultado = _hasher.VerifyHashedPassword(
                cuenta,
                cuenta.PasswordHash,
                solicitud.Contrasena);

            if (resultado == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Usuario o contraseña incorrectos.");
            }

            // Actualizamos el hash si la herramienta lo recomienda.
            if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            {
                cuenta.PasswordHash = _hasher.HashPassword(
                    cuenta, solicitud.Contrasena);

                await _contexto.SaveChangesAsync();
            }

            // Guardamos los datos necesarios para identificar la sesión.
            var datosSesion = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, cuenta.Id.ToString()),
                new Claim(ClaimTypes.Name, cuenta.NombreUsuario),
                new Claim(ClaimTypes.Role, cuenta.Rol)
            };

            var identidad = new ClaimsIdentity(
                datosSesion,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var usuarioAutenticado = new ClaimsPrincipal(identidad);

            // Iniciamos la sesión.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                usuarioAutenticado);

            return Ok(new
            {
                cuenta.Id,
                cuenta.Nombre,
                cuenta.NombreUsuario,
                cuenta.Rol
            });
        }

        // Consultamos quién tiene la sesión iniciada.
        [Authorize]
        [HttpGet("sesion")]
        public IActionResult ConsultarSesion()
        {
            return Ok(new
            {
                Id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value,
                Usuario = User.Identity?.Name,
                Rol = User.FindFirst(ClaimTypes.Role)?.Value
            });
        }

        // Cerramos la sesión actual.
        [Authorize]
        [HttpPost("salir")]
        public async Task<IActionResult> Salir()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return NoContent();
        }
    }
}