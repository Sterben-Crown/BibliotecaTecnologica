using BibliotecaTecnologica.ViewModels;

namespace BibliotecaTecnologica.Views
{
    public partial class ReportesPage : ContentPage
    {
        private readonly ReportesViewModel _viewModel;

        public ReportesPage()
        {
            InitializeComponent();

            // Conectamos la página con sus reportes.
            _viewModel = new ReportesViewModel();

            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Actualizamos los reportes al abrir la pantalla.
            await _viewModel.CargarAsync();
        }
    }
}