using BibliotecaTecnologica.Dominio.Modelos;

namespace BibliotecaTecnologica.Modelos
{
    // Datos del reporte de inventario.
    public class ReporteInventarioItem
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string NumeroSerie { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public EstadoEquipo Estado { get; set; }

        public int? RamGB { get; set; }
        public int? AlmacenamientoGB { get; set; }

        public string EstadoTexto => Estado.ToString();

        // Preparamos las características para mostrarlas.
        public string CaracteristicasTexto
        {
            get
            {
                if (!RamGB.HasValue && !AlmacenamientoGB.HasValue)
                    return "Sin características de cómputo.";

                string ram = RamGB.HasValue
                    ? $"{RamGB.Value} GB" : "No aplica";

                string almacenamiento = AlmacenamientoGB.HasValue
                    ? $"{AlmacenamientoGB.Value} GB" : "No aplica";

                return $"RAM: {ram} | Almacenamiento: {almacenamiento}";
            }
        }
    }

    // Datos del reporte de préstamos.
    public class ReportePrestamoItem
    {
        public int Id { get; set; }
        public string Equipo { get; set; } = string.Empty;
        public string Prestatario { get; set; } = string.Empty;
        public string NumeroControl { get; set; } = string.Empty;
        public string EntregadoPor { get; set; } = string.Empty;

        public DateTimeOffset FechaPrestamo { get; set; }
        public DateTimeOffset FechaLimite { get; set; }
        public DateTimeOffset? FechaDevolucion { get; set; }

        public string EstadoTexto =>
            FechaDevolucion.HasValue ? "Devuelto" : "Activo";

        public string FechaPrestamoTexto =>
            $"Prestado: {FechaPrestamo.ToLocalTime():dd/MM/yyyy HH:mm}";

        public string FechaLimiteTexto =>
            $"Fecha límite: {FechaLimite.ToLocalTime():dd/MM/yyyy HH:mm}";
    }
}