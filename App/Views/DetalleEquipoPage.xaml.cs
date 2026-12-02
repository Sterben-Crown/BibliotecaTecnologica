using BibliotecaTecnologica.Modelos;
using BibliotecaTecnologica.Servicios;
using BibliotecaTecnologica.ViewModels;

namespace BibliotecaTecnologica.Views
{
    public partial class DetalleEquipoPage : ContentPage, IQueryAttributable
    {
        private readonly DetalleEquipoViewModel _viewModel;
        private readonly ServicioInventario _servicioInventario = new();
        private int _equipoId;

        public DetalleEquipoPage()
        {
            InitializeComponent();

            _viewModel = new DetalleEquipoViewModel();
            BindingContext = _viewModel;

            _viewModel.Finalizado += RegresarAlInventario;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("id", out object? valor) &&
                int.TryParse(valor?.ToString(), out int id))
            {
                _equipoId = id;
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.CargarAsync(_equipoId);
        }

        private async void RegresarAlInventario(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }

        private void EditarComponente(object? sender, EventArgs e)
        {
            if (sender is Button boton &&
                boton.CommandParameter is ComponenteEquipoItem componente)
            {
                _viewModel.EditarComponente(componente);
            }
        }

        private async void ConfirmarEliminacionComponente(
            object? sender, EventArgs e)
        {
            bool confirmar = await DisplayAlertAsync(
                "Eliminar componente",
                "¿Quieres eliminar este componente? Si aparece en el " +
                "historial de préstamos, la API impedirá borrarlo.",
                "Eliminar", "Cancelar");

            if (confirmar)
                await _viewModel.EliminarComponenteAsync();
        }

        // El mensaje cambia dependiendo de si hay préstamos anteriores.
        private async void ConfirmarEliminacion(object? sender, EventArgs e)
        {
            if (_equipoId <= 0)
                return;

            try
            {
                var datos = await _servicioInventario
                    .PrevisualizarEliminacionAsync(_equipoId);

                if (datos.YaEstaDeBaja)
                {
                    await DisplayAlertAsync(
                        "Equipo dado de baja",
                        "Este equipo ya fue retirado del inventario.",
                        "Aceptar");
                    return;
                }

                if (datos.TienePrestamoActivo)
                {
                    await DisplayAlertAsync(
                        "Préstamo pendiente",
                        "Primero registra la devolución del equipo. " +
                        "No podemos retirarlo con un préstamo activo.",
                        "Aceptar");
                    return;
                }

                string titulo;
                string mensaje;
                string aceptar;

                if (datos.TieneHistorial)
                {
                    titulo = "Dar de baja equipo";
                    mensaje = $"{datos.Nombre} tiene " +
                        $"{datos.TotalPrestamos} préstamo(s) anteriores.\n\n" +
                        "El equipo se retirará del inventario y no podrá " +
                        "volver a prestarse.\n\n" +
                        "Se conservarán el historial de préstamos, " +
                        "devoluciones y sus componentes relacionados.";
                    aceptar = "Dar de baja";
                }
                else
                {
                    titulo = "Eliminar equipo y componentes";
                    mensaje = $"Se eliminará definitivamente {datos.Nombre} " +
                        $"junto con sus {datos.TotalComponentes} " +
                        "componente(s).\n\n" +
                        "Esta acción no se puede deshacer.";
                    aceptar = "Eliminar todo";
                }

                bool confirmar = await DisplayAlertAsync(
                    titulo, mensaje, aceptar, "Cancelar");

                if (confirmar)
                    await _viewModel.EliminarAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlertAsync(
                    "No se pudo comprobar el equipo",
                    ex.Message,
                    "Aceptar");
            }
        }
    }
}
