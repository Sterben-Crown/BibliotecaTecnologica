using System.Collections.Generic;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class Laptop : EquipoComputo
    {
        public bool BateriaFunciona { get; set; }

        public Laptop(
            int id,
            string nombre,
            string? numeroSerie,
            TipoEquipo tipo,
            int ramGB,
            int almacenamientoGB,
            TipoAlmacenamiento almacenamiento,
            bool bateriaFunciona = true,
            EstadoEquipo estado = EstadoEquipo.Disponible,
            IEnumerable<Componente>? componentes = null)
            : base(
                id,
                nombre,
                numeroSerie,
                tipo,
                FamiliaEquipo.Laptop,
                ramGB,
                almacenamientoGB,
                almacenamiento,
                estado,
                componentes)
        {
            BateriaFunciona = bateriaFunciona;
        }

        public override string ObtenerFichaTecnica()
        {
            string estadoBateria = "sí";

            if (!BateriaFunciona)
            {
                estadoBateria = "no";
            }

            return base.ObtenerFichaTecnica() +
                $" Batería funcional: {estadoBateria}.";
        }

        public override ResultadoRevision RevisarEntrega(
            IReadOnlyCollection<DetallePrestamo> detalles)
        {
            ResultadoRevision revisionGeneral =
                base.RevisarEntrega(detalles);

            List<string> incidencias =
                new List<string>(revisionGeneral.Incidencias);

            if (!BateriaFunciona)
            {
                incidencias.Add(
                    "La batería requiere revisión antes del préstamo.");
            }

            return new ResultadoRevision(Id, incidencias);
        }
    }
}