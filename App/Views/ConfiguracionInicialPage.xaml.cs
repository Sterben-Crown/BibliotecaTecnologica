using BibliotecaTecnologica.ViewModels;

namespace BibliotecaTecnologica.Views
{
    public partial class ConfiguracionInicialPage : ContentPage
    {
        public ConfiguracionInicialPage()
        {
            InitializeComponent();

            // Conectamos esta pantalla con su ViewModel.
            var viewModel = new ConfiguracionInicialViewModel();

            BindingContext = viewModel;

            // Cuando se cree el administrador, regresamos al acceso.
            viewModel.AdministradorCreado += RegresarAlAcceso;
        }

        private async void RegresarAlAcceso(
            object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}