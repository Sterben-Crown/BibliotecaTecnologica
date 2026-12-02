
using BibliotecaTecnologica.Modelos;
using BibliotecaTecnologica.Servicios;
using BibliotecaTecnologica.ViewModels;

namespace BibliotecaTecnologica.Views
{
    public partial class InventarioPage : ContentPage
    {
        private readonly InventarioViewModel _viewModel;
        private readonly ServicioFichas _servicioFichas = new();

        private bool _consultandoFicha;

        public InventarioPage()
        {
            InitializeComponent();

            _viewModel = new InventarioViewModel();

            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Actualizamos el inventario cuando entramos.
            await _viewModel.CargarAsync();
        }

        // Abrimos el formulario para registrar otro equipo.
        private async void RegistrarEquipo(
            object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(DetalleEquipoPage));
        }

        // Abrimos el formulario del equipo seleccionado.
        private async void EditarEquipo(
            object? sender, EventArgs e)
        {
            if (sender is Button boton &&
                boton.CommandParameter is int id)
            {
                var parametros = new Dictionary<string, object>
                {
                    { "id", id }
                };

                await Shell.Current.GoToAsync(
                    nameof(DetalleEquipoPage), parametros);
            }
        }

        // Consultamos la ficha técnica y las incidencias del equipo.
        private async void VerFichaEquipo(
            object? sender, EventArgs e)
        {
            if (_consultandoFicha)
                return;

            if (sender is not Button boton ||
                boton.CommandParameter is not int id)
                return;

            _consultandoFicha = true;

            try
            {
                // Pedimos la ficha que genera la API.
                FichaEquipoItem? ficha =
                    await _servicioFichas.ObtenerFichaAsync(id);

                if (ficha == null)
                {
                    await DisplayAlertAsync(
                        "Ficha técnica",
                        "No se encontró el equipo.",
                        "Cerrar");

                    return;
                }

                // Preparamos los accesorios registrados.
                string componentes = "Sin componentes registrados.";

                if (ficha.Componentes.Count > 0)
                {
                    componentes = string.Join("\n",
                        ficha.Componentes.Select(c =>
                            $"- {c.Nombre}: {c.CantidadEsperada} unidad(es)" +
                            (c.Obligatorio ? " (obligatorio)" : " (opcional)")));
                }

                // Mostramos si existen problemas para realizar la entrega.
                string revision = "Sin incidencias en la revisión de datos.";

                if (!ficha.RevisionValida)
                {
                    revision = string.Join("\n", ficha.Incidencias);
                }

                string informacion =
                    $"Tipo: {ficha.Tipo}\n" +
                    $"Estado: {ficha.Estado}\n\n" +
                    $"FICHA TÉCNICA\n{ficha.FichaTecnica}\n\n" +
                    $"COMPONENTES\n{componentes}\n\n" +
                    $"REVISIÓN PARA PRÉSTAMO\n{revision}";

                // Presentamos el resultado al usuario.
                await DisplayAlertAsync(
                    ficha.Nombre,
                    informacion,
                    "Cerrar");
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "Error de revisión",
                    ex.Message,
                    "Aceptar");
            }
            finally
            {
                _consultandoFicha = false;
            }
        }
    }
}
