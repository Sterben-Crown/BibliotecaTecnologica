using BibliotecaTecnologica.Dominio.Modelos;

namespace BibliotecaTecnologica.Api.Modelos
{
    public class TipoEquipoSolicitud
    {
        public string Nombre { get; set; } = string.Empty;

        public FamiliaEquipo? Familia { get; set; }

        public string? Descripcion { get; set; }

        public bool? Activo { get; set; }
    }
}