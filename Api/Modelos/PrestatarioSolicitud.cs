namespace BibliotecaTecnologica.Api.Modelos
{
    public class PrestatarioSolicitud
    {
        public string Nombre { get; set; } = string.Empty;

        public string NumeroControl { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;
    }
}