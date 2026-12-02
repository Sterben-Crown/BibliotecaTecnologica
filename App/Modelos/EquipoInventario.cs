
using System.Collections.Generic;
using BibliotecaTecnologica.Dominio.Interfaces;
using BibliotecaTecnologica.Dominio.Modelos;

namespace BibliotecaTecnologica.Modelos
{
    // Ahora podemos buscar este equipo usando su ID.
    public class EquipoInventario : IIdentificable
    {
        public int Id { get; set; }
        public int TipoEquipoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string NumeroSerie { get; set; } = string.Empty;
        public EstadoEquipo Estado { get; set; }
        public string TipoNombre { get; set; } = string.Empty;

        public int? RamGB { get; set; }
        public int? AlmacenamientoGB { get; set; }
        public TipoAlmacenamiento? Almacenamiento { get; set; }
        public bool? BateriaFunciona { get; set; }
        public bool? IncluyePerifericos { get; set; }
        public string? ModeloPlaca { get; set; }
        public string? Observaciones { get; set; }

        public string EstadoTexto
        {
            get
            {
                switch (Estado)
                {
                    case EstadoEquipo.Disponible:
                        return "Disponible";

                    case EstadoEquipo.Prestado:
                        return "Prestado";

                    case EstadoEquipo.Mantenimiento:
                        return "Mantenimiento";

                    case EstadoEquipo.Baja:
                        return "Baja";

                    default:
                        return "Desconocido";
                }
            }
        }

        // Preparamos las características que muestra Inventario.
        public string DatosTecnicos
        {
            get
            {
                List<string> datos = new();

                if (RamGB.HasValue)
                    datos.Add($"RAM: {RamGB.Value} GB");

                if (AlmacenamientoGB.HasValue)
                {
                    string tipo = "";

                    if (Almacenamiento.HasValue)
                    {
                        switch (Almacenamiento.Value)
                        {
                            case TipoAlmacenamiento.Hdd:
                                tipo = " (HDD)";
                                break;

                            case TipoAlmacenamiento.Ssd:
                                tipo = " (SSD)";
                                break;

                            case TipoAlmacenamiento.Mixto:
                                tipo = " (Mixto)";
                                break;
                        }
                    }

                    datos.Add(
                        $"Almacenamiento: {AlmacenamientoGB.Value} GB{tipo}");
                }

                if (BateriaFunciona.HasValue)
                {
                    string bateria = BateriaFunciona.Value
                        ? "Funciona" : "No funciona";

                    datos.Add($"Batería: {bateria}");
                }

                if (IncluyePerifericos.HasValue)
                {
                    string perifericos = IncluyePerifericos.Value
                        ? "Sí" : "No";

                    datos.Add($"Incluye periféricos: {perifericos}");
                }

                if (!string.IsNullOrWhiteSpace(ModeloPlaca))
                    datos.Add($"Modelo de placa: {ModeloPlaca}");

                if (!string.IsNullOrWhiteSpace(Observaciones))
                    datos.Add($"Observaciones: {Observaciones}");

                if (datos.Count == 0)
                    return "Sin características adicionales registradas.";

                return string.Join("\n", datos);
            }
        }
    }

    public class TipoEquipoInventario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public FamiliaEquipo Familia { get; set; }
        public bool Activo { get; set; }
    }
}
