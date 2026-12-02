using BibliotecaTecnologica.Servicios;
using BibliotecaTecnologica.ViewModels;

namespace BibliotecaTecnologica.Views
{
    public partial class AccesoPage : ContentPage
    {
        private bool _consultandoConfiguracion;

        public AccesoPage()
        {
            InitializeComponent();

            BindingContext = new AccesoViewModel();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (_consultandoConfiguracion)
                return;

            _consultandoConfiguracion = true;

            try
            {
#if WINDOWS
                // Primero revisamos si necesitamos iniciar la API.
                if (BindingContext is AccesoViewModel vista)
                {
                    vista.Mensaje = "Iniciando servidor local...";
                }

                bool servidorListo =
                    await ServicioServidorLocal.IniciarAsync();

                if (!servidorListo)
                {
                    if (BindingContext is AccesoViewModel vistaError)
                    {
                        vistaError.Mensaje =
                            "No se pudo iniciar la API.";
                    }

                    return;
                }
#endif

                // Limpiamos el mensaje cuando el servidor esté listo.
                if (BindingContext is AccesoViewModel acceso)
                {
                    acceso.Mensaje = string.Empty;
                }

                // Comprobamos si ya existe un administrador.
                var servicio = new ServicioConfiguracionInicial();

                bool pendiente = await servicio.EstaPendienteAsync();

                if (pendiente)
                {
                    await Shell.Current.GoToAsync(
                        nameof(ConfiguracionInicialPage));
                }
            }
            catch (Exception ex)
            {
                if (BindingContext is AccesoViewModel viewModel)
                {
                    viewModel.Mensaje =
                        "Error al preparar el servidor: " + ex.Message;
                }
            }
            finally
            {
                _consultandoConfiguracion = false;
            }
        }
    }
}