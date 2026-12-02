
using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using BibliotecaTecnologica.Dominio.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Administrador,Operador")]
    [Route("api/componentes")]
    public class ComponentesController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;

        public ComponentesController(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        // Mostramos todos los componentes o solo los de un equipo.
        [HttpGet]
        public async Task<IActionResult> Listar(int? equipoId)
        {
            var consulta = _contexto.ComponentesEquipo
                .AsNoTracking();

            if (equipoId.HasValue)
            {
                consulta = consulta.Where(
                    c => c.EquipoId == equipoId.Value);
            }

            var componentes = await consulta
                .OrderBy(c => c.Nombre)
                .ToListAsync();

            return Ok(componentes);
        }

        // Buscamos un componente por su ID.
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var componente = await _contexto.ComponentesEquipo
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (componente == null)
            {
                return NotFound("Componente no encontrado.");
            }

            return Ok(componente);
        }

        // Agregamos un componente a un equipo registrado.
        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] ComponenteSolicitud solicitud)
        {
            var equipo = await _contexto.Equipos
                .FindAsync(solicitud.EquipoId);

            if (equipo == null)
            {
                return NotFound("El equipo no existe.");
            }

            if (equipo.Estado == EstadoEquipo.Prestado ||
                equipo.Estado == EstadoEquipo.Baja)
            {
                return Conflict(
                    "No se pueden agregar componentes a este equipo.");
            }

            try
            {
                // Usamos la clase del dominio para validar los datos.
                Componente componente = new Componente(
                    0,
                    solicitud.EquipoId,
                    solicitud.Nombre,
                    solicitud.CantidadEsperada,
                    solicitud.Obligatorio,
                    solicitud.Modelo);

                ComponenteRegistro registro = new ComponenteRegistro
                {
                    EquipoId = componente.EquipoId,
                    Nombre = componente.Nombre,
                    Modelo = componente.Modelo,
                    CantidadEsperada = componente.CantidadEsperada,
                    Obligatorio = componente.Obligatorio
                };

                // Guardamos el componente en SQL Server.
                _contexto.ComponentesEquipo.Add(registro);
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
        }

        // Modificamos los datos de un componente.
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] ComponenteSolicitud solicitud)
        {
            var registro = await _contexto.ComponentesEquipo
                .FindAsync(id);

            if (registro == null)
            {
                return NotFound("Componente no encontrado.");
            }

            // No permitimos pasarlo a otro equipo.
            if (registro.EquipoId != solicitud.EquipoId)
            {
                return BadRequest(
                    "No puedes cambiar el equipo del componente.");
            }

            var equipo = await _contexto.Equipos
                .FindAsync(registro.EquipoId);

            if (equipo == null)
            {
                return NotFound("El equipo no existe.");
            }

            if (equipo.Estado == EstadoEquipo.Prestado ||
                equipo.Estado == EstadoEquipo.Baja)
            {
                return Conflict(
                    "No puedes modificar componentes de este equipo.");
            }

            try
            {
                // Revisamos los nuevos valores.
                Componente componente = new Componente(
                    id,
                    registro.EquipoId,
                    solicitud.Nombre,
                    solicitud.CantidadEsperada,
                    solicitud.Obligatorio,
                    solicitud.Modelo);

                registro.Nombre = componente.Nombre;
                registro.Modelo = componente.Modelo;
                registro.CantidadEsperada = componente.CantidadEsperada;
                registro.Obligatorio = componente.Obligatorio;

                await _contexto.SaveChangesAsync();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound("El componente ya no existe.");
            }
        }

        // Eliminamos componentes que no tengan historial de préstamos.
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var registro = await _contexto.ComponentesEquipo
                .FindAsync(id);

            if (registro == null)
            {
                return NotFound("Componente no encontrado.");
            }

            var equipo = await _contexto.Equipos
                .FindAsync(registro.EquipoId);

            if (equipo == null)
            {
                return NotFound("El equipo no existe.");
            }

            if (equipo.Estado == EstadoEquipo.Prestado ||
                equipo.Estado == EstadoEquipo.Baja)
            {
                return Conflict(
                    "No puedes eliminar componentes de este equipo.");
            }

            // Conservamos las piezas que ya aparecen en préstamos.
            bool tieneHistorial = await _contexto.DetallesPrestamo
                .AnyAsync(d => d.ComponenteId == id);

            if (tieneHistorial)
            {
                return Conflict(
                    "El componente tiene historial de préstamos.");
            }

            try
            {
                _contexto.ComponentesEquipo.Remove(registro);
                await _contexto.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound("El componente ya fue eliminado.");
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException errorSql &&
                      errorSql.Number == 547)
            {
                return Conflict(
                    "El componente tiene registros relacionados.");
            }
        }
    }
}
