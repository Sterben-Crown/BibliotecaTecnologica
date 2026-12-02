using BibliotecaTecnologica.Dominio.Modelos;

namespace BibliotecaTecnologica.Modelos
{
    public class EquipoFormulario
    {
        public int Id { get; set; }
        public int TipoEquipoId { get; set; }

        public string Nombre { get; set; } = string.Empty;
        public string NumeroSerie { get; set; } = string.Empty;

        // Características de las computadoras.
        public int? RamGB { get; set; }
        public int? AlmacenamientoGB { get; set; }
        public TipoAlmacenamiento? Almacenamiento { get; set; }

        // Características particulares.
        public bool? BateriaFunciona { get; set; }
        public bool? IncluyePerifericos { get; set; }
        public string? ModeloPlaca { get; set; }
        public string? Observaciones { get; set; }
    }
}