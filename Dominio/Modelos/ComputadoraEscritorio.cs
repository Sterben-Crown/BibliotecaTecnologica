using System.Collections.Generic;
using System.Linq;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class ComputadoraEscritorio : EquipoComputo
    {
        public bool IncluyePerifericos { get; set; }

        public ComputadoraEscritorio(
            int id,
            string nombre,
            string? numeroSerie,
            TipoEquipo tipo,
            int ramGB,
            int almacenamientoGB,
            TipoAlmacenamiento almacenamiento,
            bool incluyePerifericos = false,
            EstadoEquipo estado = EstadoEquipo.Disponible,
            IEnumerable<Componente>? componentes = null)
            : base(
                id,
                nombre,
                numeroSerie,
                tipo,
                FamiliaEquipo.Escritorio,
                ramGB,
                almacenamientoGB,
                almacenamiento,
                estado,
                componentes)
        {
            IncluyePerifericos = incluyePerifericos;
        }

        public override string ObtenerFichaTecnica()
        {
            string textoPerifericos = "no";

            if (IncluyePerifericos)
            {
                textoPerifericos = "sí";
            }

            return base.ObtenerFichaTecnica() +
                $" Incluye periféricos: {textoPerifericos}.";
        }

        public override ResultadoRevision RevisarEntrega(
            IReadOnlyCollection<DetallePrestamo> detalles)
        {
            ResultadoRevision revisionGeneral =
                base.RevisarEntrega(detalles);

            List<string> incidencias =
                new List<string>(revisionGeneral.Incidencias);

            if (IncluyePerifericos)
            {
                if (Componentes.Count == 0)
                {
                    incidencias.Add(
                        "Registra los periféricos incluidos como componentes.");
                }

                bool hayComponentesEntregados =
                    detalles.Any(detalle => detalle.CantidadEntregada > 0);

                if (!hayComponentesEntregados)
                {
                    incidencias.Add(
                        "La entrega debe incluir los periféricos indicados.");
                }
            }

            return new ResultadoRevision(Id, incidencias);
        }
    }
}