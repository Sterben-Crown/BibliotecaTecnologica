using System.Data;
using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using BibliotecaTecnologica.Dominio.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Administrador,Operador")]
    [Route("api/equipos")]
    public class EliminacionEquiposController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;

        public EliminacionEquiposController(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        // Antes de borrar explicamos exactamente qué ocurrirá.
        [HttpGet("{id:int}/previsualizar-eliminacion")]
        public async Task<IActionResult> PrevisualizarEliminacion(int id)
        {
            if (id <= 0)
                return BadRequest("El ID del equipo no es válido.");

            EquipoRegistro? equipo = await _contexto.Equipos
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipo == null)
                return NotFound("Equipo no encontrado.");

            int prestamos = await _contexto.Prestamos
                .CountAsync(p => p.EquipoId == id);

            bool prestamoActivo = equipo.Estado == EstadoEquipo.Prestado ||
                await _contexto.Prestamos.AnyAsync(p =>
                    p.EquipoId == id && p.FechaDevolucion == null);

            int componentes = await _contexto.ComponentesEquipo
                .CountAsync(c => c.EquipoId == id);

            return Ok(new
            {
                Nombre = equipo.Nombre,
                TieneHistorial = prestamos > 0,
                TotalPrestamos = prestamos,
                TienePrestamoActivo = prestamoActivo,
                YaEstaDeBaja = equipo.Estado == EstadoEquipo.Baja,
                TotalComponentes = componentes
            });
        }

        // Eliminar físicamente si no tiene historial; en otro caso dar de baja.
        [HttpDelete("{id:int}/con-componentes")]
        public async Task<IActionResult> EliminarConComponentes(int id)
        {
            if (id <= 0)
                return BadRequest("El ID del equipo no es válido.");

            try
            {
                // Evitamos que un préstamo simultáneo cambie la decisión.
                await using var transaccion = await _contexto.Database
                    .BeginTransactionAsync(IsolationLevel.Serializable);

                EquipoRegistro? equipo = await _contexto.Equipos
                    .FirstOrDefaultAsync(e => e.Id == id);

                if (equipo == null)
                    return NotFound("Equipo no encontrado.");

                if (equipo.Estado == EstadoEquipo.Baja)
                    return Conflict("El equipo ya está dado de baja.");

                bool prestamoActivo = equipo.Estado == EstadoEquipo.Prestado ||
                    await _contexto.Prestamos.AnyAsync(p =>
                        p.EquipoId == id && p.FechaDevolucion == null);

                if (prestamoActivo)
                {
                    return Conflict(
                        "No puedes retirar un equipo con préstamo pendiente. " +
                        "Primero registra su devolución.");
                }

                bool tieneHistorial = await _contexto.Prestamos
                    .AnyAsync(p => p.EquipoId == id);

                if (tieneHistorial)
                {
                    // Baja lógica: preservamos equipo, componentes e historial.
                    int actualizados = await _contexto.Equipos
                        .Where(e => e.Id == id && e.Estado != EstadoEquipo.Baja)
                        .ExecuteUpdateAsync(cambios => cambios
                            .SetProperty(e => e.Estado, EstadoEquipo.Baja));

                    if (actualizados != 1)
                    {
                        await transaccion.RollbackAsync();
                        return Conflict("No se pudo dar de baja el equipo.");
                    }

                    await transaccion.CommitAsync();

                    return Ok(new
                    {
                        Modo = "Baja",
                        Mensaje = "Equipo retirado del inventario. " +
                                  "Historial y componentes conservados."
                    });
                }

                // Sin historial, se permite eliminar equipo y componentes.
                int componentesEliminados = await _contexto.ComponentesEquipo
                    .Where(c => c.EquipoId == id)
                    .ExecuteDeleteAsync();

                int equiposEliminados = await _contexto.Equipos
                    .Where(e => e.Id == id)
                    .ExecuteDeleteAsync();

                if (equiposEliminados != 1)
                {
                    await transaccion.RollbackAsync();
                    return Conflict("No se pudo completar la eliminación.");
                }

                await transaccion.CommitAsync();

                return Ok(new
                {
                    Modo = "Eliminacion",
                    Mensaje = "Equipo y componentes eliminados definitivamente.",
                    ComponentesEliminados = componentesEliminados
                });
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return Conflict(
                    "El equipo tiene registros relacionados que debemos conservar.");
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sql && sql.Number == 547)
            {
                return Conflict(
                    "El equipo tiene registros relacionados que debemos conservar.");
            }
        }
    }
}
