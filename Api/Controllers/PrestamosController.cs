
using System.Data;
using System.Security.Claims;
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
    [Route("api/prestamos")]
    public class PrestamosController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;

        public PrestamosController(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        // Mostramos todos los préstamos con su equipo y alumno.
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var consulta =
                from prestamo in _contexto.Prestamos.AsNoTracking()
                join equipo in _contexto.Equipos.AsNoTracking()
                    on prestamo.EquipoId equals equipo.Id
                join alumno in _contexto.Prestatarios.AsNoTracking()
                    on prestamo.PrestatarioId equals alumno.Id
                orderby prestamo.FechaPrestamo descending
                select new
                {
                    prestamo.Id,
                    prestamo.EquipoId,
                    Equipo = equipo.Nombre,
                    prestamo.PrestatarioId,
                    Prestatario = alumno.Nombre,
                    prestamo.FechaPrestamo,
                    prestamo.FechaLimite,
                    prestamo.FechaDevolucion,
                    Estado = prestamo.FechaDevolucion == null
                        ? "Activo" : "Devuelto"
                };

            return Ok(await consulta.ToListAsync());
        }

        // Consultamos un préstamo y las piezas que se entregaron.
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var prestamo = await _contexto.Prestamos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (prestamo == null)
            {
                return NotFound("Préstamo no encontrado.");
            }

            var detalles = await _contexto.DetallesPrestamo
                .AsNoTracking()
                .Where(d => d.PrestamoId == id)
                .ToListAsync();

            return Ok(new
            {
                prestamo,
                detalles
            });
        }

        // Registramos un préstamo nuevo.
        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] PrestamoSolicitud solicitud)
        {
            // Revisamos quién está haciendo el préstamo.
            string? usuarioTexto =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(usuarioTexto, out int usuarioId))
            {
                return Unauthorized();
            }

            DateTimeOffset fechaActual = DateTimeOffset.Now;

            if (solicitud.FechaLimite <= fechaActual)
            {
                return BadRequest("La fecha límite debe ser futura.");
            }

            // Guardamos el préstamo y el estado juntos.
            await using var transaccion =
                await _contexto.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // Buscamos el equipo.
                var registroEquipo = await _contexto.Equipos
                    .FirstOrDefaultAsync(
                        e => e.Id == solicitud.EquipoId);

                if (registroEquipo == null)
                {
                    return NotFound("El equipo no existe.");
                }

                // Buscamos al alumno que recibirá el equipo.
                var registroAlumno = await _contexto.Prestatarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        p => p.Id == solicitud.PrestatarioId);

                if (registroAlumno == null)
                {
                    return NotFound("El prestatario no existe.");
                }

                // Consultamos el tipo de equipo.
                var registroTipo = await _contexto.TiposEquipo
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        t => t.Id == registroEquipo.TipoEquipoId);

                if (registroTipo == null)
                {
                    return BadRequest("El tipo de equipo no existe.");
                }

                // Consultamos los accesorios que tiene registrados.
                var componentes = await _contexto.ComponentesEquipo
                    .AsNoTracking()
                    .Where(c => c.EquipoId == registroEquipo.Id)
                    .ToListAsync();

                // Reconstruimos nuestras clases del Dominio.
                Equipo equipo = ConstruirEquipo(
                    registroEquipo,
                    registroTipo,
                    componentes);

                Prestatario alumno = new Prestatario(
                    registroAlumno.Id,
                    registroAlumno.Nombre,
                    registroAlumno.NumeroControl,
                    registroAlumno.Activo);

                // Si no seleccionamos piezas, usamos las obligatorias.
                List<ComponenteEntregaSolicitud> seleccion =
                    solicitud.Componentes ??
                    componentes
                        .Where(c => c.Obligatorio)
                        .Select(c => new ComponenteEntregaSolicitud
                        {
                            ComponenteId = c.Id,
                            CantidadEntregada = c.CantidadEsperada
                        })
                        .ToList();

                List<DetallePrestamo> detalles = new();

                // Preparamos los accesorios que vamos a entregar.
                foreach (var seleccionado in seleccion)
                {
                    var componente = componentes.FirstOrDefault(
                        c => c.Id == seleccionado.ComponenteId);

                    if (componente == null)
                    {
                        return BadRequest(
                            "Uno de los componentes no pertenece al equipo.");
                    }

                    detalles.Add(new DetallePrestamo(
                        0,
                        componente.Id,
                        componente.Nombre,
                        componente.Modelo,
                        seleccionado.CantidadEntregada));
                }

                // Aplicamos las validaciones que ya programamos.
                Prestamo prestamo = Prestamo.Crear(
                    equipo,
                    alumno,
                    usuarioId,
                    fechaActual,
                    solicitud.FechaLimite,
                    detalles,
                    solicitud.Observaciones);

                // Preparamos el registro para SQL Server.
                PrestamoRegistro registro = new PrestamoRegistro
                {
                    EquipoId = prestamo.EquipoId,
                    PrestatarioId = prestamo.PrestatarioId,
                    UsuarioEntregaId = prestamo.UsuarioEntregaId,
                    FechaPrestamo = prestamo.FechaPrestamo,
                    FechaLimite = prestamo.FechaLimite,
                    ObservacionesEntrega =
                        prestamo.ObservacionesEntrega
                };

                _contexto.Prestamos.Add(registro);

                // Marcamos el equipo como prestado.
                registroEquipo.Estado = equipo.Estado;

                await _contexto.SaveChangesAsync();

                // Guardamos también los componentes entregados.
                foreach (DetallePrestamo detalle in prestamo.Detalles)
                {
                    _contexto.DetallesPrestamo.Add(
                        new DetallePrestamoRegistro
                        {
                            PrestamoId = registro.Id,
                            ComponenteId = detalle.ComponenteId,
                            NombreComponente = detalle.NombreComponente,
                            Modelo = detalle.Modelo,
                            CantidadEntregada = detalle.CantidadEntregada
                        });
                }

                await _contexto.SaveChangesAsync();

                // Confirmamos todos los cambios.
                await transaccion.CommitAsync();

                return Ok(new
                {
                    registro.Id,
                    registro.EquipoId,
                    registro.PrestatarioId,
                    registro.FechaPrestamo,
                    registro.FechaLimite,
                    Estado = "Activo"
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException error &&
                      (error.Number == 2601 || error.Number == 2627))
            {
                return Conflict(
                    "El equipo ya tiene un préstamo activo.");
            }
        }

        // Recibimos un equipo prestado y registramos su devolución.
        [HttpPut("{id:int}/devolver")]
        public async Task<IActionResult> Devolver(
            int id,
            [FromBody] DevolucionSolicitud solicitud)
        {
            // Revisamos qué usuario está recibiendo el equipo.
            string? usuarioTexto =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(usuarioTexto, out int usuarioId))
            {
                return Unauthorized();
            }

            // Todos los cambios de la devolución se guardan juntos.
            await using var transaccion =
                await _contexto.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                // Buscamos el préstamo que queremos cerrar.
                var registro = await _contexto.Prestamos
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (registro == null)
                {
                    return NotFound("El préstamo no existe.");
                }

                if (registro.FechaDevolucion.HasValue)
                {
                    return Conflict("Este préstamo ya fue devuelto.");
                }

                // Buscamos el equipo que se había prestado.
                var registroEquipo = await _contexto.Equipos
                    .FirstOrDefaultAsync(e => e.Id == registro.EquipoId);

                if (registroEquipo == null)
                {
                    return NotFound("El equipo no existe.");
                }

                // Recuperamos el tipo para saber qué clase utilizar.
                var registroTipo = await _contexto.TiposEquipo
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        t => t.Id == registroEquipo.TipoEquipoId);

                if (registroTipo == null)
                {
                    return NotFound("No se encontró el tipo de equipo.");
                }

                // Recuperamos los accesorios que tiene registrados.
                var piezas = await _contexto.ComponentesEquipo
                    .AsNoTracking()
                    .Where(c => c.EquipoId == registro.EquipoId)
                    .ToListAsync();

                // Recuperamos los accesorios que realmente se entregaron.
                var detallesGuardados = await _contexto.DetallesPrestamo
                    .Where(d => d.PrestamoId == id)
                    .ToListAsync();

                // Reconstruimos el equipo con las clases del Dominio.
                Equipo equipo = ConstruirEquipo(
                    registroEquipo,
                    registroTipo,
                    piezas);

                List<DetallePrestamo> detalles = new();

                foreach (var detalle in detallesGuardados)
                {
                    detalles.Add(new DetallePrestamo(
                        detalle.Id,
                        detalle.ComponenteId,
                        detalle.NombreComponente,
                        detalle.Modelo,
                        detalle.CantidadEntregada,
                        detalle.CantidadDevuelta));
                }

                // Reconstruimos el préstamo que vamos a devolver.
                Prestamo prestamo = new Prestamo(
                    registro.Id,
                    registro.EquipoId,
                    registro.PrestatarioId,
                    registro.UsuarioEntregaId,
                    registro.FechaPrestamo,
                    registro.FechaLimite,
                    detalles,
                    registro.ObservacionesEntrega,
                    registro.UsuarioRecepcionId,
                    registro.FechaDevolucion,
                    registro.ObservacionesDevolucion,
                    registro.DanadoAlDevolver);

                // Si no capturamos cantidades, se registra todo como devuelto.
                Dictionary<int, int> cantidades =
                    solicitud.CantidadesDevueltas ??
                    detallesGuardados.ToDictionary(
                        d => d.ComponenteId,
                        d => d.CantidadEntregada);

                // Aplicamos las reglas de devolución que ya tenemos.
                prestamo.RegistrarDevolucion(
                    equipo,
                    usuarioId,
                    DateTimeOffset.Now,
                    cantidades,
                    solicitud.Danado,
                    solicitud.Observaciones);

                // Registramos quién recibió el equipo y cuándo.
                registro.UsuarioRecepcionId =
                    prestamo.UsuarioRecepcionId;

                registro.FechaDevolucion =
                    prestamo.FechaDevolucion;

                registro.ObservacionesDevolucion =
                    prestamo.ObservacionesDevolucion;

                registro.DanadoAlDevolver =
                    prestamo.DanadoAlDevolver;

                // Actualizamos las cantidades que regresaron.
                foreach (var detalle in detallesGuardados)
                {
                    DetallePrestamo recibido = prestamo.Detalles.First(
                        d => d.ComponenteId == detalle.ComponenteId);

                    detalle.CantidadDevuelta =
                        recibido.CantidadDevuelta;
                }

                // Cambiamos el estado del equipo.
                registroEquipo.Estado = equipo.Estado;

                // Guardamos todos los cambios en SQL Server.
                await _contexto.SaveChangesAsync();

                await transaccion.CommitAsync();

                return Ok(new
                {
                    mensaje = "Devolución registrada correctamente.",
                    prestamoId = registro.Id,
                    estadoEquipo = equipo.Estado.ToString(),
                    tieneFaltantes = prestamo.TieneFaltantes
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // Aquí identificamos si es laptop, escritorio, kit o equipo general.
        private static Equipo ConstruirEquipo(
            EquipoRegistro registro,
            TipoEquipoRegistro tipoRegistro,
            List<ComponenteRegistro> piezas)
        {
            TipoEquipo tipo = new TipoEquipo(
                tipoRegistro.Id,
                tipoRegistro.Nombre,
                tipoRegistro.Familia,
                tipoRegistro.Descripcion,
                tipoRegistro.Activo);

            List<Componente> componentes = new();

            // Recuperamos los accesorios del equipo.
            foreach (ComponenteRegistro pieza in piezas)
            {
                componentes.Add(new Componente(
                    pieza.Id,
                    pieza.EquipoId,
                    pieza.Nombre,
                    pieza.CantidadEsperada,
                    pieza.Obligatorio,
                    pieza.Modelo));
            }

            // Dependiendo de la familia creamos el equipo correspondiente.
            switch (tipo.Familia)
            {
                case FamiliaEquipo.Laptop:

                    if (!registro.RamGB.HasValue ||
                        !registro.AlmacenamientoGB.HasValue ||
                        !registro.Almacenamiento.HasValue ||
                        !registro.BateriaFunciona.HasValue)
                    {
                        throw new InvalidOperationException(
                            "Faltan características de la laptop.");
                    }

                    return new Laptop(
                        registro.Id,
                        registro.Nombre,
                        registro.NumeroSerie,
                        tipo,
                        registro.RamGB.Value,
                        registro.AlmacenamientoGB.Value,
                        registro.Almacenamiento.Value,
                        registro.BateriaFunciona.Value,
                        registro.Estado,
                        componentes);

                case FamiliaEquipo.Escritorio:

                    if (!registro.RamGB.HasValue ||
                        !registro.AlmacenamientoGB.HasValue ||
                        !registro.Almacenamiento.HasValue)
                    {
                        throw new InvalidOperationException(
                            "Faltan características de la computadora.");
                    }

                    return new ComputadoraEscritorio(
                        registro.Id,
                        registro.Nombre,
                        registro.NumeroSerie,
                        tipo,
                        registro.RamGB.Value,
                        registro.AlmacenamientoGB.Value,
                        registro.Almacenamiento.Value,
                        registro.IncluyePerifericos ?? false,
                        registro.Estado,
                        componentes);

                case FamiliaEquipo.KitElectronica:

                    return new KitElectronica(
                        registro.Id,
                        registro.Nombre,
                        registro.NumeroSerie,
                        tipo,
                        registro.ModeloPlaca ?? string.Empty,
                        registro.Estado,
                        componentes);

                case FamiliaEquipo.General:

                    return new EquipoGeneral(
                        registro.Id,
                        registro.Nombre,
                        registro.NumeroSerie,
                        tipo,
                        registro.Observaciones,
                        registro.Estado,
                        componentes);

                default:

                    throw new ArgumentException(
                        "La familia del equipo no es válida.");
            }
        }
    }
}
