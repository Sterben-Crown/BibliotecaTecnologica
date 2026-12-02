
using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using BibliotecaTecnologica.Dominio.Modelos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Route("api/equipos")]
    public class EquiposController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;

        public EquiposController(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        // Mostramos todos los equipos que tenemos registrados.
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var equipos = await _contexto.Equipos
                .AsNoTracking()
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            return Ok(equipos);
        }

        // Buscamos un equipo usando su ID.
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Obtener(int id)
        {
            var equipo = await _contexto.Equipos
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (equipo == null)
            {
                return NotFound("Equipo no encontrado.");
            }

            return Ok(equipo);
        }

        // Registramos un equipo nuevo en la base de datos.
        [HttpPost]
        public async Task<IActionResult> Crear(
            [FromBody] EquipoSolicitud solicitud)
        {
            // Primero revisamos que el tipo de equipo exista.
            var tipo = await _contexto.TiposEquipo
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == solicitud.TipoEquipoId);

            if (tipo == null || !tipo.Activo)
            {
                return BadRequest(
                    "El tipo de equipo no existe o está desactivado.");
            }

            try
            {
                // Creamos el equipo y revisamos sus datos.
                Equipo modelo = ConstruirEquipo(solicitud, tipo);

                // Revisamos que no exista otro con el mismo número de serie.
                bool serieRepetida = false;

                if (!string.IsNullOrWhiteSpace(modelo.NumeroSerie))
                {
                    serieRepetida = await _contexto.Equipos
                        .AnyAsync(e => e.NumeroSerie == modelo.NumeroSerie);
                }

                if (serieRepetida)
                {
                    return Conflict(
                        "Ya existe un equipo con ese número de serie.");
                }

                // Preparamos el registro que vamos a guardar.
                EquipoRegistro registro = new EquipoRegistro
                {
                    TipoEquipoId = tipo.Id,
                    Estado = EstadoEquipo.Disponible
                };

                CopiarDatos(registro, modelo);

                // Guardamos el equipo y regresamos sus datos.
                _contexto.Equipos.Add(registro);
                await _contexto.SaveChangesAsync();

                return CreatedAtAction(
                    nameof(Obtener),
                    new { id = registro.Id },
                    registro);
            }
            catch (ArgumentException ex)
            {
                // Si algún dato no es válido, avisamos cuál fue el problema.
                return BadRequest(ex.Message);
            }
            catch (DbUpdateException ex) when (EsDuplicado(ex))
            {
                return Conflict(
                    "Ya existe un equipo con ese número de serie.");
            }
        }

        // Modificamos los datos de un equipo que ya existe.
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            [FromBody] EquipoSolicitud solicitud)
        {
            // Buscamos el equipo que queremos modificar.
            var registro = await _contexto.Equipos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (registro == null)
            {
                return NotFound("Equipo no encontrado.");
            }

            // No dejamos editar equipos prestados o dados de baja.
            if (registro.Estado == EstadoEquipo.Prestado ||
                registro.Estado == EstadoEquipo.Baja)
            {
                return Conflict(
                    "No puedes modificar un equipo prestado o dado de baja.");
            }

            // Por ahora no permitimos cambiar el tipo de un equipo.
            if (registro.TipoEquipoId != solicitud.TipoEquipoId)
            {
                return BadRequest(
                    "No puedes cambiar el tipo de un equipo existente.");
            }

            var tipo = await _contexto.TiposEquipo
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == registro.TipoEquipoId);

            if (tipo == null)
            {
                return BadRequest("El tipo de equipo ya no existe.");
            }

            try
            {
                // Revisamos los nuevos datos antes de guardarlos.
                Equipo modelo = ConstruirEquipo(solicitud, tipo);

                // Comprobamos que la serie no pertenezca a otro equipo.
                bool serieRepetida = false;

                if (!string.IsNullOrWhiteSpace(modelo.NumeroSerie))
                {
                    serieRepetida = await _contexto.Equipos
                        .AnyAsync(e =>
                            e.Id != id &&
                            e.NumeroSerie == modelo.NumeroSerie);
                }

                if (serieRepetida)
                {
                    return Conflict(
                        "Otro equipo ya utiliza ese número de serie.");
                }

                // Pasamos los datos nuevos al registro y guardamos.
                CopiarDatos(registro, modelo);

                await _contexto.SaveChangesAsync();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound("El equipo ya no existe.");
            }
            catch (DbUpdateException ex) when (EsDuplicado(ex))
            {
                return Conflict(
                    "Otro equipo ya utiliza ese número de serie.");
            }
        }

        // Eliminamos un equipo cuando no tenga registros relacionados.
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var registro = await _contexto.Equipos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (registro == null)
            {
                return NotFound("Equipo no encontrado.");
            }

            // Si ya tuvo préstamos, conservamos su historial.
            bool tienePrestamos = await _contexto.Prestamos
                .AnyAsync(p => p.EquipoId == id);

            if (tienePrestamos)
            {
                return Conflict(
                    "El equipo tiene historial de préstamos y no puede eliminarse.");
            }

            // Tampoco lo borramos si todavía tiene componentes registrados.
            bool tieneComponentes = await _contexto.ComponentesEquipo
                .AnyAsync(c => c.EquipoId == id);

            if (tieneComponentes)
            {
                return Conflict(
                    "Primero debes retirar los componentes registrados.");
            }

            try
            {
                // Si todo está bien, eliminamos el registro.
                _contexto.Equipos.Remove(registro);

                await _contexto.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                return NotFound("El equipo ya fue eliminado.");
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException errorSql &&
                      errorSql.Number == 547)
            {
                return Conflict(
                    "No se puede eliminar porque tiene registros relacionados.");
            }
        }

        // Dependiendo del tipo, creamos una laptop, escritorio, kit o equipo general.
        private static Equipo ConstruirEquipo(
            EquipoSolicitud solicitud,
            TipoEquipoRegistro tipoRegistro)
        {
            TipoEquipo tipo = new TipoEquipo(
                tipoRegistro.Id,
                tipoRegistro.Nombre,
                tipoRegistro.Familia,
                tipoRegistro.Descripcion,
                tipoRegistro.Activo);

            switch (tipo.Familia)
            {
                // Datos necesarios para registrar una laptop.
                case FamiliaEquipo.Laptop:

                    if (!solicitud.RamGB.HasValue ||
                        !solicitud.AlmacenamientoGB.HasValue ||
                        !solicitud.Almacenamiento.HasValue ||
                        !solicitud.BateriaFunciona.HasValue)
                    {
                        throw new ArgumentException(
                            "La laptop necesita RAM, almacenamiento y estado de batería.");
                    }

                    return new Laptop(
                        0,
                        solicitud.Nombre,
                        solicitud.NumeroSerie,
                        tipo,
                        solicitud.RamGB.Value,
                        solicitud.AlmacenamientoGB.Value,
                        solicitud.Almacenamiento.Value,
                        solicitud.BateriaFunciona.Value);

                // Datos necesarios para una computadora de escritorio.
                case FamiliaEquipo.Escritorio:

                    if (!solicitud.RamGB.HasValue ||
                        !solicitud.AlmacenamientoGB.HasValue ||
                        !solicitud.Almacenamiento.HasValue ||
                        !solicitud.IncluyePerifericos.HasValue)
                    {
                        throw new ArgumentException(
                            "La computadora necesita RAM, almacenamiento y datos de periféricos.");
                    }

                    return new ComputadoraEscritorio(
                        0,
                        solicitud.Nombre,
                        solicitud.NumeroSerie,
                        tipo,
                        solicitud.RamGB.Value,
                        solicitud.AlmacenamientoGB.Value,
                        solicitud.Almacenamiento.Value,
                        solicitud.IncluyePerifericos.Value);

                // Para los kits necesitamos saber qué placa utilizan.
                case FamiliaEquipo.KitElectronica:

                    return new KitElectronica(
                        0,
                        solicitud.Nombre,
                        solicitud.NumeroSerie,
                        tipo,
                        solicitud.ModeloPlaca ?? string.Empty);

                // Los demás equipos utilizan las características generales.
                case FamiliaEquipo.General:

                    return new EquipoGeneral(
                        0,
                        solicitud.Nombre,
                        solicitud.NumeroSerie,
                        tipo,
                        solicitud.Observaciones);

                default:

                    throw new ArgumentException(
                        "La familia del equipo no es válida.");
            }
        }

        // Copiamos las características del equipo al registro de SQL.
        private static void CopiarDatos(
            EquipoRegistro registro,
            Equipo modelo)
        {
            // Estos datos los tienen todos los equipos.
            registro.Nombre = modelo.Nombre;
            registro.NumeroSerie = modelo.NumeroSerie;

            // Limpiamos los campos especiales antes de asignarlos.
            registro.RamGB = null;
            registro.AlmacenamientoGB = null;
            registro.Almacenamiento = null;
            registro.BateriaFunciona = null;
            registro.IncluyePerifericos = null;
            registro.ModeloPlaca = null;
            registro.Observaciones = string.Empty;

            // Si es laptop, guardamos RAM, almacenamiento y batería.
            if (modelo is Laptop laptop)
            {
                registro.RamGB = laptop.RamGB;
                registro.AlmacenamientoGB = laptop.AlmacenamientoGB;
                registro.Almacenamiento = laptop.Almacenamiento;
                registro.BateriaFunciona = laptop.BateriaFunciona;
            }

            // Si es de escritorio, guardamos sus características.
            else if (modelo is ComputadoraEscritorio escritorio)
            {
                registro.RamGB = escritorio.RamGB;
                registro.AlmacenamientoGB = escritorio.AlmacenamientoGB;
                registro.Almacenamiento = escritorio.Almacenamiento;
                registro.IncluyePerifericos = escritorio.IncluyePerifericos;
            }

            // Si es un kit, guardamos el modelo de la placa.
            else if (modelo is KitElectronica kit)
            {
                registro.ModeloPlaca = kit.ModeloPlaca;
            }

            // Para otros equipos guardamos las observaciones.
            else if (modelo is EquipoGeneral general)
            {
                registro.Observaciones = general.Observaciones;
            }
        }

        // Revisamos si SQL rechazó un dato porque estaba repetido.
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
