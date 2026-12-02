using BibliotecaTecnologica.ViewModels;

namespace BibliotecaTecnologica.Views
{
    public partial class PrestatariosPage : ContentPage
    {
        private readonly PrestatariosViewModel _viewModel;

        public PrestatariosPage()
        {
            InitializeComponent();

            _viewModel = new PrestatariosViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Cargamos los alumnos al abrir la pantalla.
            await _viewModel.CargarAsync();
        }

        // Confirmamos antes de eliminar.
        private async void ConfirmarEliminacion(
            object? sender, EventArgs e)
        {
            bool confirmar = await DisplayAlertAsync(
                "Eliminar alumno",
                "¿Seguro que quieres eliminar este registro?",
                "Eliminar",
                "Cancelar");

            if (confirmar)
            {
                await _viewModel.EliminarAsync();
            }
        }
    }
}