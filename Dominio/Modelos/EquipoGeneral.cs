using System.Collections.Generic;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class EquipoGeneral : Equipo
    {
        private string _observaciones = string.Empty;

        public string Observaciones
        {
            get => _observaciones;
            set => _observaciones = Validacion.Opcional(
                value, nameof(Observaciones));
        }

        public EquipoGeneral(
            int id,
            string nombre,
            string? numeroSerie,
            TipoEquipo tipo,
            string? observaciones = null,
            EstadoEquipo estado = EstadoEquipo.Disponible,
            IEnumerable<Componente>? componentes = null)
            : base(
                id,
                nombre,
                numeroSerie,
                tipo,
                FamiliaEquipo.General,
                estado,
                componentes)
        {
            Observaciones = observaciones ?? string.Empty;
        }

        public override string ObtenerFichaTecnica()
        {
            return $"{Tipo.Nombre}: {Nombre}. {Observaciones}".Trim();
        }
    }
}