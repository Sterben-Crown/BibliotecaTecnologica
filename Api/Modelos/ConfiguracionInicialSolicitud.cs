namespace BibliotecaTecnologica.Api.Modelos
{
    public class ConfiguracionInicialSolicitud
    {
        public string Nombre { get; set; } = string.Empty;

        public string NombreUsuario { get; set; } = string.Empty;

        public string Contrasena { get; set; } = string.Empty;

        public string ConfirmarContrasena { get; set; } = string.Empty;
    }
}