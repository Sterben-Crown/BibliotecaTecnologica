using BibliotecaTecnologica.ViewModels;

namespace BibliotecaTecnologica.Views
{
    public partial class UsuariosPage : ContentPage
    {
        private readonly UsuariosViewModel _viewModel;

        public UsuariosPage()
        {
            InitializeComponent();

            _viewModel = new UsuariosViewModel();

            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Cargamos las cuentas al abrir la pantalla.
            await _viewModel.CargarAsync();
        }
    }
}