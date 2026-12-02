namespace BibliotecaTecnologica.Modelos
{
    public class UsuarioItem
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string NombreUsuario { get; set; } = string.Empty;

        public string Rol { get; set; } = "Operador";

        public bool Activo { get; set; } = true;

        // Mostramos el estado con palabras.
        public string EstadoTexto
        {
            get => Activo ? "Activo" : "Inactivo";
        }
    }
}