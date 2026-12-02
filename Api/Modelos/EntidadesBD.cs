using System;
using BibliotecaTecnologica.Dominio.Modelos;

namespace BibliotecaTecnologica.Api.Modelos
{
    public class TipoEquipoRegistro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public FamiliaEquipo Familia { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }

    public class EquipoRegistro
    {
        public int Id { get; set; }
        public int TipoEquipoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string NumeroSerie { get; set; } = string.Empty;
        public EstadoEquipo Estado { get; set; } = EstadoEquipo.Disponible;

        public int? RamGB { get; set; }
        public int? AlmacenamientoGB { get; set; }
        public TipoAlmacenamiento? Almacenamiento { get; set; }

        public bool? BateriaFunciona { get; set; }
        public bool? IncluyePerifericos { get; set; }
        public string? ModeloPlaca { get; set; }

        public string Observaciones { get; set; } = string.Empty;
    }

    public class ComponenteRegistro
    {
        public int Id { get; set; }
        public int EquipoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int CantidadEsperada { get; set; }
        public bool Obligatorio { get; set; } = true;
    }

    public class PrestatarioRegistro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string NumeroControl { get; set; } = string.Empty;
        public bool Activo { get; set; } = true;
    }

    public class UsuarioSistemaRegistro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Rol { get; set; } = "Operador";
        public bool Activo { get; set; } = true;
    }

    public class PrestamoRegistro
    {
        public int Id { get; set; }
        public int EquipoId { get; set; }
        public int PrestatarioId { get; set; }

        public int UsuarioEntregaId { get; set; }
        public int? UsuarioRecepcionId { get; set; }

        public DateTimeOffset FechaPrestamo { get; set; }
        public DateTimeOffset FechaLimite { get; set; }
        public DateTimeOffset? FechaDevolucion { get; set; }

        public string ObservacionesEntrega { get; set; } = string.Empty;
        public string ObservacionesDevolucion { get; set; } = string.Empty;

        public bool DanadoAlDevolver { get; set; }
    }

    public class DetallePrestamoRegistro
    {
        public int Id { get; set; }
        public int PrestamoId { get; set; }
        public int ComponenteId { get; set; }

        public string NombreComponente { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;

        public int CantidadEntregada { get; set; }
        public int? CantidadDevuelta { get; set; }
    }
}