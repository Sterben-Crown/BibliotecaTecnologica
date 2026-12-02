using System;

namespace BibliotecaTecnologica.Modelos
{
    // Componente registrado para un equipo del inventario.
    public class ComponenteEquipoItem
    {
        public int Id { get; set; }
        public int EquipoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int CantidadEsperada { get; set; } = 1;
        public bool Obligatorio { get; set; } = true;

        // Estos textos se usan únicamente en la pantalla.
        public string ModeloTexto => string.IsNullOrWhiteSpace(Modelo)
            ? "Sin modelo especificado"
            : $"Modelo: {Modelo}";

        public string Resumen =>
            $"Cantidad: {CantidadEsperada} · " +
            (Obligatorio ? "Obligatorio" : "Opcional");
    }
}
