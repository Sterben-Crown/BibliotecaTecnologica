using BibliotecaTecnologica.ViewModels;

namespace BibliotecaTecnologica.Views
{
    public partial class PrestamosPage : ContentPage
    {
        private readonly PrestamosViewModel _viewModel;

        public PrestamosPage()
        {
            InitializeComponent();

            _viewModel = new PrestamosViewModel();

            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Cargamos los préstamos al abrir la pantalla.
            await _viewModel.CargarAsync();
        }

        // Confirmamos antes de registrar una devolución.
        private async void ConfirmarDevolucion(
            object? sender, EventArgs e)
        {
            if (sender is Button boton &&
                boton.CommandParameter is int id)
            {
                bool confirmar = await DisplayAlertAsync(
                    "Registrar devolución",
                    "¿Confirmas que regresaron el equipo y todos sus accesorios completos y sin daños?",
                    "Sí, devolver",
                    "Cancelar");

                if (confirmar)
                {
                    await _viewModel.DevolverAsync(id);
                }
            }
        }
    }
}