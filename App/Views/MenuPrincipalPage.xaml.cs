
using BibliotecaTecnologica.Servicios;

namespace BibliotecaTecnologica.Views
{
    public partial class MenuPrincipalPage : ContentPage
    {
        private readonly ServicioUsuarios _servicioUsuarios = new();
        private readonly ServicioAcceso _servicioAcceso = new();

        private bool _cerrandoSesion;

        public MenuPrincipalPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            UsuariosButton.IsVisible = false;

            try
            {
                // Comprobamos que el usuario siga conectado.
                bool sesionActiva =
                    await _servicioAcceso.SesionActivaAsync();

                if (!sesionActiva)
                {
                    await Shell.Current.GoToAsync("//AccesoPage");
                    return;
                }

                // Solo mostramos Usuarios a los administradores.
                UsuariosButton.IsVisible =
                    await _servicioUsuarios.EsAdministradorAsync();
            }
            catch (Exception)
            {
                // Si falla la comprobación, ocultamos Usuarios.
                UsuariosButton.IsVisible = false;
            }
        }

        // Abrimos el inventario.
        private async void AbrirInventario(
            object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(InventarioPage));
        }

        // Abrimos los prestatarios.
        private async void AbrirPrestatarios(
            object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(PrestatariosPage));
        }

        // Abrimos los préstamos.
        private async void AbrirPrestamos(
            object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(PrestamosPage));
        }

        // Abrimos los reportes.
        private async void AbrirReportes(
            object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(ReportesPage));
        }

        // Solo el administrador podrá utilizar esta opción.
        private async void AbrirUsuarios(
            object? sender, EventArgs e)
        {
            if (!await _servicioUsuarios.EsAdministradorAsync())
                return;

            await Shell.Current.GoToAsync(
                nameof(UsuariosPage));
        }

        // Cerramos la sesión y regresamos al inicio.
        private async void CerrarSesion(
            object? sender, EventArgs e)
        {
            if (_cerrandoSesion)
                return;

            _cerrandoSesion = true;

            try
            {
                // Le pedimos a la API que cierre nuestra sesión.
                using var respuesta = await ClienteApi.Http.PostAsync(
                    "api/acceso/salir", null);

                if (!respuesta.IsSuccessStatusCode)
                {
                    await DisplayAlertAsync(
                        "Cerrar sesión",
                        "No se pudo cerrar la sesión.",
                        "Aceptar");

                    return;
                }

                // Regresamos a la pantalla de acceso.
                await Shell.Current.GoToAsync("//AccesoPage");
            }
            catch (Exception)
            {
                await DisplayAlertAsync(
                    "Error",
                    "No se pudo conectar con el servidor.",
                    "Aceptar");
            }
            finally
            {
                _cerrandoSesion = false;
            }
        }
    }
}
