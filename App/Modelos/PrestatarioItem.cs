using BibliotecaTecnologica.Dominio.Interfaces;

namespace BibliotecaTecnologica.Modelos
{
    // Los prestatarios también se pueden buscar por ID.
    public class PrestatarioItem : IIdentificable
    {
        public int Id { get; set; }

        public string Nombre { get; set; } = string.Empty;

        public string NumeroControl { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public string EstadoTexto
        {
            get => Activo ? "Activo" : "Inactivo";
        }
    }
}