
using BibliotecaTecnologica.Api.Datos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Administrador,Operador")]
    [Route("api/reportes")]
    public class ReportesController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;

        public ReportesController(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        // Primer JOIN: equipos con sus tipos.
        [HttpGet("inventario")]
        public async Task<IActionResult> ReporteInventario()
        {
            var consulta =
                from equipo in _contexto.Equipos.AsNoTracking()
                join tipo in _contexto.TiposEquipo.AsNoTracking()
                    on equipo.TipoEquipoId equals tipo.Id
                orderby equipo.Nombre
                select new
                {
                    equipo.Id,
                    equipo.Nombre,
                    equipo.NumeroSerie,
                    Tipo = tipo.Nombre,
                    equipo.Estado,
                    equipo.RamGB,
                    equipo.AlmacenamientoGB
                };

            return Ok(await consulta.ToListAsync());
        }

        // Segundo JOIN: préstamos, equipos, alumnos y usuarios.
        [HttpGet("prestamos")]
        public async Task<IActionResult> ReportePrestamos()
        {
            var consulta =
                from prestamo in _contexto.Prestamos.AsNoTracking()

                join equipo in _contexto.Equipos.AsNoTracking()
                    on prestamo.EquipoId equals equipo.Id

                join alumno in _contexto.Prestatarios.AsNoTracking()
                    on prestamo.PrestatarioId equals alumno.Id

                join usuario in _contexto.UsuariosSistema.AsNoTracking()
                    on prestamo.UsuarioEntregaId equals usuario.Id

                orderby prestamo.FechaPrestamo descending

                select new
                {
                    prestamo.Id,
                    Equipo = equipo.Nombre,
                    Prestatario = alumno.Nombre,
                    alumno.NumeroControl,
                    EntregadoPor = usuario.NombreUsuario,
                    prestamo.FechaPrestamo,
                    prestamo.FechaLimite,
                    prestamo.FechaDevolucion
                };

            return Ok(await consulta.ToListAsync());
        }
    }
}
