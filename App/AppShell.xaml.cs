using BibliotecaTecnologica.Views;

namespace BibliotecaTecnologica
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                nameof(ConfiguracionInicialPage),
                typeof(ConfiguracionInicialPage));

            Routing.RegisterRoute(
                nameof(UsuariosPage),
                typeof(UsuariosPage));

            Routing.RegisterRoute(
                nameof(InventarioPage),
                typeof(InventarioPage));

            Routing.RegisterRoute(
                nameof(DetalleEquipoPage),
                typeof(DetalleEquipoPage));

            Routing.RegisterRoute(
                nameof(PrestatariosPage),
                typeof(PrestatariosPage));

            Routing.RegisterRoute(
                nameof(PrestamosPage),
                typeof(PrestamosPage));

            // Registramos la pantalla de reportes.
            Routing.RegisterRoute(
                nameof(ReportesPage),
                typeof(ReportesPage));
        }
    }
}