using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using BibliotecaTecnologica.Dominio.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Route("api/prestatarios")]
    public class PrestatariosController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;

        public PrestatariosController(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var prestatarios = await _contexto.Prestatarios
                .AsNoTracking()
                .OrderBy(p => p.Nombre)
                .ToListAsync();

            return Ok(prestatarios);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var prestatario = await _contexto.Prestatarios
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prestatario == null)
            {
                return NotFound("Prestatario no encontrado.");
            }

            return Ok(prestatario);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] PrestatarioSolicitud solicitud)
        {
            try
            {
                // Validamos utilizando nuestra clase del dominio.
                Prestatario nuevo = new Prestatario(
                    0,
                    solicitud.Nombre,
                    solicitud.NumeroControl,
                    solicitud.Activo);

                bool existe = await _contexto.Prestatarios
                    .AnyAsync(p => p.NumeroControl == nuevo.NumeroControl);

                if (existe)
                {
                    return Conflict("El número de control ya existe.");
                }

                PrestatarioRegistro registro = new PrestatarioRegistro
                {
                    Nombre = nuevo.Nombre,
                    NumeroControl = nuevo.NumeroControl,
                    Activo = nuevo.Activo
                };

                _contexto.Prestatarios.Add(registro);
                await _contexto.SaveChangesAsync();

                return CreatedAtAction(
                    nameof(Obtener),
                    new { id = registro.Id },
                    registro);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateException ex) when (EsDuplicado(ex))
            {
                return Conflict("El número de control ya existe.");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] PrestatarioSolicitud solicitud)
        {
            var registro = await _contexto.Prestatarios.FindAsync(id);

            if (registro == null)
            {
                return NotFound("Prestatario no encontrado.");
            }

            try
            {
                Prestatario validado = new Prestatario(
                    id,
                    solicitud.Nombre,
                    solicitud.NumeroControl,
                    solicitud.Activo);

                bool existe = await _contexto.Prestatarios
                    .AnyAsync(p => p.Id != id &&
                                   p.NumeroControl == validado.NumeroControl);

                if (existe)
                {
                    return Conflict("El número de control ya existe.");
                }

                registro.Nombre = validado.Nombre;
                registro.NumeroControl = validado.NumeroControl;
                registro.Activo = validado.Activo;

                await _contexto.SaveChangesAsync();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound("El prestatario ya no existe.");
            }
            catch (DbUpdateException ex) when (EsDuplicado(ex))
            {
                return Conflict("El número de control ya existe.");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var registro = await _contexto.Prestatarios.FindAsync(id);

            if (registro == null)
            {
                return NotFound("Prestatario no encontrado.");
            }

            bool tienePrestamos = await _contexto.Prestamos
                .AnyAsync(p => p.PrestatarioId == id);

            if (tienePrestamos)
            {
                return Conflict(
                    "El prestatario tiene historial de préstamos. " +
                    "Puedes desactivarlo en lugar de eliminarlo.");
            }

            try
            {
                _contexto.Prestatarios.Remove(registro);
                await _contexto.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound("El prestatario ya fue eliminado.");
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException errorSql &&
                      errorSql.Number == 547)
            {
                return Conflict(
                    "No se puede eliminar porque existen registros relacionados.");
            }
        }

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