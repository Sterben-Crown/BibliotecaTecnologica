
using System.Security.Claims;
using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Administrador")]
    [Route("api/usuarios")]
    public class UsuariosController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;
        private readonly IPasswordHasher<UsuarioSistemaRegistro> _hasher;

        public UsuariosController(
            BibliotecaContext contexto,
            IPasswordHasher<UsuarioSistemaRegistro> hasher)
        {
            _contexto = contexto;
            _hasher = hasher;
        }

        // Comprobamos que el administrador siga activo.
        private async Task<bool> EsAdministradorActivo()
        {
            string? texto = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(texto, out int id))
                return false;

            return await _contexto.UsuariosSistema.AnyAsync(
                u => u.Id == id &&
                     u.Activo &&
                     u.Rol == "Administrador");
        }

        // Consultamos los usuarios, sin mostrar contraseñas.
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            if (!await EsAdministradorActivo())
                return Forbid();

            var usuarios = await _contexto.UsuariosSistema
                .AsNoTracking()
                .OrderBy(u => u.Nombre)
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.NombreUsuario,
                    u.Rol,
                    u.Activo
                })
                .ToListAsync();

            return Ok(usuarios);
        }

        // Buscamos un usuario por su ID.
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            if (!await EsAdministradorActivo())
                return Forbid();

            var usuario = await _contexto.UsuariosSistema
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new
                {
                    u.Id,
                    u.Nombre,
                    u.NombreUsuario,
                    u.Rol,
                    u.Activo
                })
                .FirstOrDefaultAsync();

            if (usuario == null)
                return NotFound("Usuario no encontrado.");

            return Ok(usuario);
        }

        // Registramos una cuenta nueva.
        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] UsuarioCrearSolicitud solicitud)
        {
            if (!await EsAdministradorActivo())
                return Forbid();

            string nombre = solicitud.Nombre?.Trim() ?? "";
            string usuario = solicitud.NombreUsuario?.Trim() ?? "";
            string rol = solicitud.Rol?.Trim() ?? "";

            string? error = ValidarDatos(nombre, usuario, rol);

            if (error != null)
                return BadRequest(error);

            if (string.IsNullOrWhiteSpace(solicitud.Contrasena) ||
                solicitud.Contrasena.Length < 8 ||
                solicitud.Contrasena.Length > 128)
            {
                return BadRequest(
                    "La contraseña debe tener entre 8 y 128 caracteres.");
            }

            // No permitimos nombres de acceso repetidos.
            bool existe = await _contexto.UsuariosSistema
                .AnyAsync(u => u.NombreUsuario == usuario);

            if (existe)
                return Conflict("Ese nombre de usuario ya existe.");

            UsuarioSistemaRegistro cuenta = new()
            {
                Nombre = nombre,
                NombreUsuario = usuario,
                Rol = rol,
                Activo = true
            };

            // Guardamos el hash, nunca la contraseña original.
            cuenta.PasswordHash = _hasher.HashPassword(
                cuenta, solicitud.Contrasena);

            try
            {
                _contexto.UsuariosSistema.Add(cuenta);

                await _contexto.SaveChangesAsync();

                return CreatedAtAction(
                    nameof(Obtener),
                    new { id = cuenta.Id },
                    new
                    {
                        cuenta.Id,
                        cuenta.Nombre,
                        cuenta.NombreUsuario,
                        cuenta.Rol,
                        cuenta.Activo
                    });
            }
            catch (DbUpdateException ex) when (EsDuplicado(ex))
            {
                return Conflict("Ese nombre de usuario ya existe.");
            }
        }

        // Modificamos los datos de una cuenta existente.
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] UsuarioEditarSolicitud solicitud)
        {
            if (!await EsAdministradorActivo())
                return Forbid();

            UsuarioSistemaRegistro? cuenta =
                await _contexto.UsuariosSistema.FindAsync(id);

            if (cuenta == null)
                return NotFound("Usuario no encontrado.");

            string nombre = solicitud.Nombre?.Trim() ?? "";
            string usuario = solicitud.NombreUsuario?.Trim() ?? "";
            string rol = solicitud.Rol?.Trim() ?? "";

            string? error = ValidarDatos(nombre, usuario, rol);

            if (error != null)
                return BadRequest(error);

            // No dejamos desactivar la propia cuenta administradora.
            string? textoIdActual = User.FindFirst(
                ClaimTypes.NameIdentifier)?.Value;

            int.TryParse(textoIdActual, out int idActual);

            if (id == idActual &&
                (!solicitud.Activo || rol != "Administrador"))
            {
                return BadRequest(
                    "No puedes desactivar tu propia cuenta administradora.");
            }

            // Debe quedar al menos un administrador activo.
            bool dejaDeSerAdministrador =
                cuenta.Rol == "Administrador" &&
                cuenta.Activo &&
                (rol != "Administrador" || !solicitud.Activo);

            if (dejaDeSerAdministrador)
            {
                bool existeOtro = await _contexto.UsuariosSistema
                    .AnyAsync(u =>
                        u.Id != id &&
                        u.Rol == "Administrador" &&
                        u.Activo);

                if (!existeOtro)
                {
                    return Conflict(
                        "Debe existir al menos un administrador activo.");
                }
            }

            // Revisamos si otro usuario ya utiliza ese nombre.
            bool repetido = await _contexto.UsuariosSistema
                .AnyAsync(u =>
                    u.Id != id &&
                    u.NombreUsuario == usuario);

            if (repetido)
                return Conflict("Ese nombre de usuario ya existe.");

            // Solo cambiamos la contraseña si se escribió una nueva.
            if (!string.IsNullOrEmpty(solicitud.Contrasena))
            {
                if (string.IsNullOrWhiteSpace(solicitud.Contrasena) ||
                    solicitud.Contrasena.Length < 8 ||
                    solicitud.Contrasena.Length > 128)
                {
                    return BadRequest(
                        "La nueva contraseña debe tener entre 8 y 128 caracteres.");
                }

                cuenta.PasswordHash = _hasher.HashPassword(
                    cuenta, solicitud.Contrasena);
            }

            cuenta.Nombre = nombre;
            cuenta.NombreUsuario = usuario;
            cuenta.Rol = rol;
            cuenta.Activo = solicitud.Activo;

            try
            {
                await _contexto.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound("El usuario ya no existe.");
            }
            catch (DbUpdateException ex) when (EsDuplicado(ex))
            {
                return Conflict("Ese nombre de usuario ya existe.");
            }
        }

        // Revisamos que los datos básicos estén correctos.
        private static string? ValidarDatos(
            string nombre, string usuario, string rol)
        {
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(usuario))
            {
                return "El nombre y el usuario son obligatorios.";
            }

            if (nombre.Length > 100 || usuario.Length > 50)
            {
                return "El nombre o usuario supera la longitud permitida.";
            }

            if (rol != "Administrador" && rol != "Operador")
            {
                return "Selecciona Administrador u Operador.";
            }

            return null;
        }

        // Identificamos errores de nombres repetidos en SQL.
        private static bool EsDuplicado(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException errorSql)
            {
                return errorSql.Number == 2601 ||
                       errorSql.Number == 2627;
            }

            return false;
        }
    }
}
