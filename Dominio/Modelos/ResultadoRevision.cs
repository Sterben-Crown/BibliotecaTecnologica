using System;
using System.Collections.Generic;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class ResultadoRevision
    {
        public int EquipoId { get; }
        public IReadOnlyList<string> Incidencias { get; }

        public bool EsValido
        {
            get { return Incidencias.Count == 0; }
        }

        public ResultadoRevision(
            int equipoId,
            IEnumerable<string> incidencias)
        {
            EquipoId = Validacion.Entero(
                equipoId, nameof(equipoId));

            if (incidencias is null)
            {
                throw new ArgumentNullException(nameof(incidencias));
            }

            List<string> copia = new List<string>(incidencias);

            Incidencias = copia.AsReadOnly();
        }
    }
}