using BibliotecaTecnologica.Dominio.Interfaces;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class Componente : IIdentificable
    {
        public int Id { get; }
        public int EquipoId { get; }
        public string Nombre { get; }
        public string Modelo { get; }
        public int CantidadEsperada { get; }
        public bool Obligatorio { get; }

        public Componente(
            int id,
            int equipoId,
            string nombre,
            int cantidadEsperada,
            bool obligatorio = true,
            string? modelo = null)
        {
            Id = Validacion.Entero(id, nameof(id));

            EquipoId = Validacion.Entero(
                equipoId, nameof(equipoId));

            Nombre = Validacion.Texto(
                nombre, nameof(nombre), 100);

            Modelo = Validacion.Opcional(
                modelo, nameof(modelo), 100);

            CantidadEsperada = Validacion.Entero(
                cantidadEsperada, nameof(cantidadEsperada), 1);

            Obligatorio = obligatorio;
        }
    }
}