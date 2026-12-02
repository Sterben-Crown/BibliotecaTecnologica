using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using BibliotecaTecnologica.Dominio.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Route("api/tipos-equipo")]
    public class TiposEquipoController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;

        public TiposEquipoController(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        [HttpGet]
        public async Task<IActionResult> Listar(
            CancellationToken cancellationToken)
        {
            List<TipoEquipoRegistro> tipos = await _contexto.TiposEquipo
                .AsNoTracking()
                .OrderBy(t => t.Nombre)
                .ToListAsync(cancellationToken);

            return Ok(tipos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(
            int id,
            CancellationToken cancellationToken)
        {
            TipoEquipoRegistro? registro = await _contexto.TiposEquipo
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    t => t.Id == id,
                    cancellationToken);

            if (registro == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el tipo de equipo."
                });
            }

            return Ok(registro);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] TipoEquipoSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            try
            {
                TipoEquipo tipo = ValidarSolicitud(0, solicitud);

                bool nombreRepetido = await _contexto.TiposEquipo
                    .AnyAsync(
                        t => t.Nombre == tipo.Nombre,
                        cancellationToken);

                if (nombreRepetido)
                {
                    return Conflict(new
                    {
                        mensaje = "Ya existe un tipo de equipo con ese nombre."
                    });
                }

                TipoEquipoRegistro registro = new TipoEquipoRegistro
                {
                    Nombre = tipo.Nombre,
                    Familia = tipo.Familia,
                    Descripcion = tipo.Descripcion,
                    Activo = tipo.Activo
                };

                _contexto.TiposEquipo.Add(registro);

                await _contexto.SaveChangesAsync(cancellationToken);

                return CreatedAtAction(
                    nameof(Obtener),
                    new { id = registro.Id },
                    registro);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
            catch (DbUpdateException ex)
            {
                if (EsNombreDuplicado(ex))
                {
                    return Conflict(new
                    {
                        mensaje = "Ya existe un tipo de equipo con ese nombre."
                    });
                }

                throw;
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] TipoEquipoSolicitud solicitud,
            CancellationToken cancellationToken)
        {
            TipoEquipoRegistro? registro = await _contexto.TiposEquipo
                .FirstOrDefaultAsync(
                    t => t.Id == id,
                    cancellationToken);

            if (registro == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el tipo de equipo."
                });
            }

            try
            {
                TipoEquipo tipo = ValidarSolicitud(id, solicitud);

                if (tipo.Familia != registro.Familia)
                {
                    return BadRequest(new
                    {
                        mensaje = "La familia se elige al crear el tipo y no puede cambiarse después."
                    });
                }

                bool nombreRepetido = await _contexto.TiposEquipo
                    .AnyAsync(
                        t => t.Id != id && t.Nombre == tipo.Nombre,
                        cancellationToken);

                if (nombreRepetido)
                {
                    return Conflict(new
                    {
                        mensaje = "Ya existe otro tipo de equipo con ese nombre."
                    });
                }

                registro.Nombre = tipo.Nombre;
                registro.Descripcion = tipo.Descripcion;
                registro.Activo = tipo.Activo;

                await _contexto.SaveChangesAsync(cancellationToken);

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    mensaje = ex.Message
                });
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound(new
                {
                    mensaje = "El tipo de equipo fue eliminado. Actualiza la lista."
                });
            }
            catch (DbUpdateException ex)
            {
                if (EsNombreDuplicado(ex))
                {
                    return Conflict(new
                    {
                        mensaje = "Ya existe otro tipo de equipo con ese nombre."
                    });
                }

                throw;
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(
            int id,
            CancellationToken cancellationToken)
        {
            TipoEquipoRegistro? registro = await _contexto.TiposEquipo
                .FirstOrDefaultAsync(
                    t => t.Id == id,
                    cancellationToken);

            if (registro == null)
            {
                return NotFound(new
                {
                    mensaje = "No se encontró el tipo de equipo."
                });
            }

            bool tieneEquipos = await _contexto.Equipos
                .AnyAsync(
                    e => e.TipoEquipoId == id,
                    cancellationToken);

            if (tieneEquipos)
            {
                return Conflict(new
                {
                    mensaje = "Este tipo tiene equipos registrados. Puedes desactivarlo en lugar de eliminarlo."
                });
            }

            try
            {
                _contexto.TiposEquipo.Remove(registro);

                await _contexto.SaveChangesAsync(cancellationToken);

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound(new
                {
                    mensaje = "El tipo de equipo ya fue eliminado."
                });
            }
            catch (DbUpdateException ex)
            {
                if (ex.InnerException is SqlException errorSql
                    && errorSql.Number == 547)
                {
                    return Conflict(new
                    {
                        mensaje = "No se puede eliminar el tipo porque tiene registros relacionados."
                    });
                }

                throw;
            }
        }

        private static TipoEquipo ValidarSolicitud(
            int id,
            TipoEquipoSolicitud solicitud)
        {
            if (!solicitud.Familia.HasValue)
            {
                throw new ArgumentException(
                    "Debes seleccionar la familia del equipo.");
            }

            if (!solicitud.Activo.HasValue)
            {
                throw new ArgumentException(
                    "Debes indicar si el tipo está activo.");
            }

            return new TipoEquipo(
                id,
                solicitud.Nombre,
                solicitud.Familia.Value,
                solicitud.Descripcion,
                solicitud.Activo.Value);
        }

        private static bool EsNombreDuplicado(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException errorSql)
            {
                return errorSql.Number == 2601
                    || errorSql.Number == 2627;
            }

            return false;
        }
    }
}