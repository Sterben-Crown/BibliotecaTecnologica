
using BibliotecaTecnologica.Api.Datos;
using BibliotecaTecnologica.Api.Modelos;
using BibliotecaTecnologica.Dominio.Modelos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Controllers
{
    [ApiController]
    [Authorize(Roles = "Administrador,Operador")]
    [Route("api/fichas")]
    public class FichasController : ControllerBase
    {
        private readonly BibliotecaContext _contexto;

        public FichasController(BibliotecaContext contexto)
        {
            _contexto = contexto;
        }

        // Consultamos las fichas de todos los equipos.
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            // Recuperamos los datos guardados en SQL Server.
            var registros = await _contexto.Equipos
                .AsNoTracking()
                .OrderBy(e => e.Nombre)
                .ToListAsync();

            var tipos = await _contexto.TiposEquipo
                .AsNoTracking()
                .ToDictionaryAsync(t => t.Id);

            var componentes = await _contexto.ComponentesEquipo
                .AsNoTracking()
                .ToListAsync();

            // Guardamos diferentes equipos usando su clase base.
            List<Equipo> inventario = new();

            try
            {
                foreach (var registro in registros)
                {
                    if (!tipos.TryGetValue(
                        registro.TipoEquipoId, out var tipoRegistro))
                    {
                        return Conflict(
                            "Hay un equipo sin tipo registrado.");
                    }

                    // Buscamos las piezas de este equipo.
                    var piezas = componentes
                        .Where(c => c.EquipoId == registro.Id)
                        .ToList();

                    // Construimos el tipo de equipo correspondiente.
                    Equipo equipo = ConstruirEquipo(
                        registro, tipoRegistro, piezas);

                    inventario.Add(equipo);
                }

                var fichas = new List<object>();

                // Aquí demostramos el polimorfismo.
                foreach (Equipo equipo in inventario)
                {
                    // Preparamos una entrega con las piezas registradas.
                    List<DetallePrestamo> entrega = new();

                    foreach (Componente pieza in equipo.Componentes)
                    {
                        entrega.Add(new DetallePrestamo(
                            0,
                            pieza.Id,
                            pieza.Nombre,
                            pieza.Modelo,
                            pieza.CantidadEsperada));
                    }

                    // Cada clase revisa según sus propias reglas.
                    ResultadoRevision revision =
                        equipo.RevisarEntrega(entrega);

                    // Cada clase también genera su ficha particular.
                    string ficha = equipo.ObtenerFichaTecnica();

                    fichas.Add(new
                    {
                        equipo.Id,
                        equipo.Nombre,
                        Tipo = equipo.Tipo.Nombre,
                        Estado = equipo.Estado.ToString(),
                        FichaTecnica = ficha,
                        RevisionValida = revision.EsValido,
                        Incidencias = revision.Incidencias,

                        Componentes = equipo.Componentes.Select(c => new
                        {
                            c.Nombre,
                            c.Modelo,
                            c.CantidadEsperada,
                            c.Obligatorio
                        }).ToList()
                    });
                }

                return Ok(fichas);
            }
            catch (ArgumentException ex)
            {
                return Conflict(
                    "Hay datos de equipos que deben corregirse: " +
                    ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        // Convertimos los registros SQL a clases de nuestro Dominio.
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

            foreach (var pieza in piezas)
            {
                componentes.Add(new Componente(
                    pieza.Id,
                    pieza.EquipoId,
                    pieza.Nombre,
                    pieza.CantidadEsperada,
                    pieza.Obligatorio,
                    pieza.Modelo));
            }

            // Las computadoras necesitan sus datos de hardware.
            if (tipo.Familia == FamiliaEquipo.Laptop ||
                tipo.Familia == FamiliaEquipo.Escritorio)
            {
                if (!registro.RamGB.HasValue ||
                    !registro.AlmacenamientoGB.HasValue ||
                    !registro.Almacenamiento.HasValue)
                {
                    throw new InvalidOperationException(
                        $"Faltan datos técnicos de {registro.Nombre}.");
                }
            }

            switch (tipo.Familia)
            {
                case FamiliaEquipo.Laptop:

                    if (!registro.BateriaFunciona.HasValue)
                    {
                        throw new InvalidOperationException(
                            $"Falta el estado de batería de {registro.Nombre}.");
                    }

                    return new Laptop(
                        registro.Id,
                        registro.Nombre,
                        registro.NumeroSerie,
                        tipo,
                        registro.RamGB!.Value,
                        registro.AlmacenamientoGB!.Value,
                        registro.Almacenamiento!.Value,
                        registro.BateriaFunciona.Value,
                        registro.Estado,
                        componentes);

                case FamiliaEquipo.Escritorio:

                    return new ComputadoraEscritorio(
                        registro.Id,
                        registro.Nombre,
                        registro.NumeroSerie,
                        tipo,
                        registro.RamGB!.Value,
                        registro.AlmacenamientoGB!.Value,
                        registro.Almacenamiento!.Value,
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
