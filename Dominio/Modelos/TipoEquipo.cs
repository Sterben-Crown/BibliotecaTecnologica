using System;
using BibliotecaTecnologica.Dominio.Interfaces;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class TipoEquipo : IIdentificable
    {
        private string _nombre = string.Empty;
        private string _descripcion = string.Empty;

        public int Id { get; }

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                _nombre = Validacion.Texto(
                    value, nameof(Nombre), 100);
            }
        }

        public FamiliaEquipo Familia { get; }

        public string Descripcion
        {
            get { return _descripcion; }
            set
            {
                _descripcion = Validacion.Opcional(
                    value, nameof(Descripcion), 500);
            }
        }

        public bool Activo { get; private set; }

        public TipoEquipo(
            int id,
            string nombre,
            FamiliaEquipo familia,
            string? descripcion = null,
            bool activo = true)
        {
            Id = Validacion.Entero(id, nameof(id));
            Nombre = nombre;

            if (!Enum.IsDefined(typeof(FamiliaEquipo), familia))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(familia),
                    familia,
                    "La familia del equipo no es válida.");
            }

            Familia = familia;
            Descripcion = descripcion ?? string.Empty;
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