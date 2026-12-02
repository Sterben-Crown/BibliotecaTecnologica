using System;
using BibliotecaTecnologica.Dominio.Interfaces;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class DetallePrestamo : IIdentificable
    {
        public int Id { get; }
        public int ComponenteId { get; }
        public string NombreComponente { get; }
        public string Modelo { get; }
        public int CantidadEntregada { get; }
        public int? CantidadDevuelta { get; private set; }

        public DetallePrestamo(
            int id,
            int componenteId,
            string nombreComponente,
            string? modelo,
            int cantidadEntregada,
            int? cantidadDevuelta = null)
        {
            Id = Validacion.Entero(id, nameof(id));

            ComponenteId = Validacion.Entero(
                componenteId, nameof(componenteId), 1);

            NombreComponente = Validacion.Texto(
                nombreComponente, nameof(nombreComponente), 100);

            Modelo = Validacion.Opcional(
                modelo, nameof(modelo), 100);

            CantidadEntregada = Validacion.Entero(
                cantidadEntregada, nameof(cantidadEntregada));

            CantidadDevuelta = cantidadDevuelta.HasValue
                ? ValidarCantidadDevuelta(cantidadDevuelta.Value)
                : null;
        }

        internal void RegistrarRecepcion(int cantidad)
        {
            if (CantidadDevuelta.HasValue)
            {
                throw new InvalidOperationException(
                    "La recepción de este componente ya fue registrada.");
            }

            CantidadDevuelta = ValidarCantidadDevuelta(cantidad);
        }

        private int ValidarCantidadDevuelta(int cantidad)
        {
            Validacion.Entero(cantidad, nameof(cantidad));

            if (cantidad > CantidadEntregada)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(cantidad),
                    cantidad,
                    "La cantidad devuelta no puede superar la cantidad entregada.");
            }

            return cantidad;
        }
    }
}