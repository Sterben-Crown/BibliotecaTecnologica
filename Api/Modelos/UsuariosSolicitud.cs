namespace BibliotecaTecnologica.Api.Modelos
{
    // Datos para registrar una cuenta nueva.
    public class UsuarioCrearSolicitud
    {
        public string Nombre { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public string Rol { get; set; } = "Operador";
    }

    // Datos para modificar una cuenta existente.
    public class UsuarioEditarSolicitud
    {
        public string Nombre { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string? Contrasena { get; set; }
        public string Rol { get; set; } = "Operador";
        public bool Activo { get; set; } = true;
    }
}