
namespace BibliotecaTecnologica.Modelos
{
    public class FichaEquipoItem
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public string FichaTecnica { get; set; } = string.Empty;

        public bool RevisionValida { get; set; }

        public List<string> Incidencias { get; set; } = new();

        public List<ComponenteFichaItem> Componentes { get; set; } = new();
    }

    // Accesorios que aparecen en la ficha del equipo.
    public class ComponenteFichaItem
    {
        public string Nombre { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int CantidadEsperada { get; set; }
        public bool Obligatorio { get; set; }
    }
}
