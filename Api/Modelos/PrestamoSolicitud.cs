namespace BibliotecaTecnologica.Api.Modelos
{
    public class PrestamoSolicitud
    {
        public int EquipoId { get; set; }
        public int PrestatarioId { get; set; }
        public DateTimeOffset FechaLimite { get; set; }
        public string Observaciones { get; set; } = string.Empty;

        // Si no indicamos componentes, incluimos los obligatorios.
        public List<ComponenteEntregaSolicitud>? Componentes { get; set; }
    }

    public class ComponenteEntregaSolicitud
    {
        public int ComponenteId { get; set; }
        public int CantidadEntregada { get; set; }
    }
}