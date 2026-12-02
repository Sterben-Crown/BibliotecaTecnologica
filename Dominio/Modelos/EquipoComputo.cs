using System;
using System.Collections.Generic;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public abstract class EquipoComputo : Equipo
    {
        private int _ramGB;
        private int _almacenamientoGB;

        public int RamGB
        {
            get => _ramGB;
            set => _ramGB = Validacion.Entero(value, nameof(RamGB), 1);
        }

        public int AlmacenamientoGB
        {
            get => _almacenamientoGB;
            set => _almacenamientoGB = Validacion.Entero(
                value, nameof(AlmacenamientoGB), 1);
        }

        public TipoAlmacenamiento Almacenamiento { get; }

        protected EquipoComputo(
            int id,
            string nombre,
            string? numeroSerie,
            TipoEquipo tipo,
            FamiliaEquipo familia,
            int ramGB,
            int almacenamientoGB,
            TipoAlmacenamiento almacenamiento,
            EstadoEquipo estado,
            IEnumerable<Componente>? componentes)
            : base(id, nombre, numeroSerie, tipo, familia, estado, componentes)
        {
            if (!Enum.IsDefined(almacenamiento))
            {
                throw new ArgumentException(
                    "El tipo de almacenamiento no es válido.");
            }

            RamGB = ramGB;
            AlmacenamientoGB = almacenamientoGB;
            Almacenamiento = almacenamiento;
        }

        public override string ObtenerFichaTecnica()
        {
            return $"{Nombre}: RAM {RamGB} GB, " +
                   $"almacenamiento {AlmacenamientoGB} GB ({Almacenamiento}).";
        }
    }
}