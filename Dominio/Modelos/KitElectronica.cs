using System.Collections.Generic;
using System.Linq;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class KitElectronica : Equipo
    {
        private string _modeloPlaca = string.Empty;

        public string ModeloPlaca
        {
            get => _modeloPlaca;
            set => _modeloPlaca = Validacion.Texto(
                value, nameof(ModeloPlaca));
        }

        public KitElectronica(
            int id,
            string nombre,
            string? numeroSerie,
            TipoEquipo tipo,
            string modeloPlaca,
            EstadoEquipo estado = EstadoEquipo.Disponible,
            IEnumerable<Componente>? componentes = null)
            : base(
                id,
                nombre,
                numeroSerie,
                tipo,
                FamiliaEquipo.KitElectronica,
                estado,
                componentes)
        {
            ModeloPlaca = modeloPlaca;
        }

        public override string ObtenerFichaTecnica()
        {
            return $"{Nombre}: placa {ModeloPlaca}, " +
                $"{Componentes.Count} registros de componentes.";
        }

        public override ResultadoRevision RevisarEntrega(
            IReadOnlyCollection<DetallePrestamo> detalles)
        {
            ResultadoRevision revisionGeneral =
                base.RevisarEntrega(detalles);

            List<string> incidencias =
                new List<string>(revisionGeneral.Incidencias);

            if (Componentes.Count == 0)
            {
                incidencias.Add(
                    "Registra las piezas que forman el kit.");
            }

            bool hayPiezasEntregadas =
                detalles.Any(detalle => detalle.CantidadEntregada > 0);

            if (!hayPiezasEntregadas)
            {
                incidencias.Add(
                    "El kit debe entregarse con sus piezas.");
            }

            return new ResultadoRevision(Id, incidencias);
        }
    }
}