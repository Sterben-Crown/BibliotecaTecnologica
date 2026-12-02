using BibliotecaTecnologica.Dominio.Interfaces;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class Prestatario : IIdentificable
    {
        private string _nombre = string.Empty;
        private string _numeroControl = string.Empty;

        public int Id { get; }

        public string Nombre
        {
            get => _nombre;
            set => _nombre = Validacion.Texto(
                value, nameof(Nombre), 100);
        }

        public string NumeroControl
        {
            get => _numeroControl;
            set => _numeroControl = Validacion.Texto(
                value, nameof(NumeroControl), 30);
        }

        public bool Activo { get; private set; }

        public Prestatario(
            int id,
            string nombre,
            string numeroControl,
            bool activo = true)
        {
            Id = Validacion.Entero(id, nameof(id));
            Nombre = nombre;
            NumeroControl = numeroControl;
            Activo = activo;
        }

        public void Activar()
        {
            Activo = true;
        }

        public void Desactivar()
        {
            Activo = false;
        }
    }
}