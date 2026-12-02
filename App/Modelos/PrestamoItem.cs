namespace BibliotecaTecnologica.Modelos
{
    public class PrestamoItem
    {
        public int Id { get; set; }
        public int EquipoId { get; set; }
        public string Equipo { get; set; } = string.Empty;

        public int PrestatarioId { get; set; }
        public string Prestatario { get; set; } = string.Empty;

        public DateTimeOffset FechaPrestamo { get; set; }
        public DateTimeOffset FechaLimite { get; set; }
        public DateTimeOffset? FechaDevolucion { get; set; }

        public string Estado { get; set; } = string.Empty;

        // Mostramos cuándo debe regresar el equipo.
        public string FechaLimiteTexto
        {
            get => $"Devolver antes del: {FechaLimite:dd/MM/yyyy HH:mm}";
        }

        // Solo permitimos devolver préstamos activos.
        public bool PuedeDevolver
        {
            get => !FechaDevolucion.HasValue;
        }
    }
}