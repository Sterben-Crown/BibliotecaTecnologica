using BibliotecaTecnologica.Servicios;

namespace BibliotecaTecnologica
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(
            IActivationState? activationState)
        {
            // Creamos la ventana principal de la aplicación.
            Window ventana = new Window(new AppShell());

#if WINDOWS
            // Cuando cerramos MAUI, también cerramos la API
            // si fue nuestra aplicación quien la inició.
            ventana.Destroying += (sender, e) =>
            {
                ServicioServidorLocal.Detener();
            };
#endif

            return ventana;
        }
    }
}