namespace BibliotecaTecnologica.Api.Modelos
{
    public class DevolucionSolicitud
    {
        public bool Danado { get; set; } = false;

        public string? Observaciones { get; set; }

        // Si no indicamos cantidades, se devuelve todo lo prestado.
        public Dictionary<int, int>? CantidadesDevueltas { get; set; }
    }
}