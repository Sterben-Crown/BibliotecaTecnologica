
using System.Data;
using System.Net;
using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Route("api/configuracion-inicial")]
    public class ConfiguracionInicialController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;
        private readonly IPasswordHasher<UsuarioSistemaRegistro> _hasher;

        public ConfiguracionInicialController(
            BibliotecaContext contexto,
            IPasswordHasher<UsuarioSistemaRegistro> hasher)
        {
            _contexto = contexto;
            _hasher = hasher;
        }

        // Revisamos si la solicitud viene de esta computadora.
        private bool EsLocal()
        {
            IPAddress? ip = HttpContext.Connection.RemoteIpAddress;

            return ip != null && IPAddress.IsLoopback(ip);
        }

        // Comprobamos si todavía falta crear el administrador.
        [HttpGet("pendiente")]
        public async Task<IActionResult> ConsultarEstado()
        {
            if (!EsLocal())
            {
                return StatusCode(403,
                    "La configuración inicial solo se permite en el servidor.");
            }

            bool existenUsuarios =
                await _contexto.UsuariosSistema.AnyAsync();

            return Ok(new { pendiente = !existenUsuarios });
        }

        // Creamos el primer administrador desde MAUI.
        [HttpPost("crear-administrador")]
        public async Task<IActionResult> CrearAdministrador(
            [FromBody] ConfiguracionInicialSolicitud solicitud)
        {
            // Por seguridad, esto solo se hace desde la computadora.
            if (!EsLocal())
            {
                return StatusCode(403,
                    "La configuración inicial solo se permite en el servidor.");
            }

            // Limpiamos espacios en el nombre y el usuario.
            string nombre = solicitud.Nombre?.Trim() ?? "";
            string usuario = solicitud.NombreUsuario?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(usuario))
            {
                return BadRequest("El nombre y el usuario son obligatorios.");
            }

            if (nombre.Length > 100 || usuario.Length > 50)
            {
                return BadRequest("El nombre o usuario es demasiado largo.");
            }

            if (solicitud.Contrasena == null ||
                solicitud.Contrasena.Length < 8 ||
                solicitud.Contrasena.Length > 128)
            {
                return BadRequest(
                    "La contraseña debe tener entre 8 y 128 caracteres.");
            }

            if (solicitud.Contrasena != solicitud.ConfirmarContrasena)
            {
                return BadRequest("Las contraseñas no coinciden.");
            }

            // La transacción protege la comprobación y el guardado.
            await using var transaccion =
                await _contexto.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            // Solo se puede crear el primer usuario una vez.
            bool existenUsuarios =
                await _contexto.UsuariosSistema.AnyAsync();

            if (existenUsuarios)
            {
                return Conflict(
                    "La configuración inicial ya fue realizada.");
            }

            UsuarioSistemaRegistro administrador =
                new UsuarioSistemaRegistro
                {
                    Nombre = nombre,
                    NombreUsuario = usuario,
                    Rol = "Administrador",
                    Activo = true
                };

            // Guardamos el hash, nunca la contraseña original.
            administrador.PasswordHash = _hasher.HashPassword(
                administrador, solicitud.Contrasena);

            _contexto.UsuariosSistema.Add(administrador);

            await _contexto.SaveChangesAsync();
            await transaccion.CommitAsync();

            // Solo devolvemos datos públicos del usuario.
            return Ok(new
            {
                administrador.Id,
                administrador.Nombre,
                administrador.NombreUsuario,
                administrador.Rol
            });
        }
    }
}
