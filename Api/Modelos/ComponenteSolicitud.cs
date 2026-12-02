namespace BibliotecaTecnologica.Api.Modelos
{
    public class ComponenteSolicitud
    {
        public int EquipoId { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string? Modelo { get; set; }

        public int CantidadEsperada { get; set; }

        public bool Obligatorio { get; set; } = true;
    }
}