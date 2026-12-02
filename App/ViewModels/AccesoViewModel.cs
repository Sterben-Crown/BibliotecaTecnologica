using BibliotecaTecnologica.Servicios;
using Microsoft.Maui.Controls;

namespace BibliotecaTecnologica.ViewModels
{
    public class AccesoViewModel : ViewModelBase
    {
        private readonly ServicioAcceso _servicio = new();

        private string _usuario = string.Empty;
        private string _contrasena = string.Empty;
        private string _mensaje = string.Empty;
        private bool _ocupado;

        public string Usuario
        {
            get => _usuario;
            set
            {
                _usuario = value ?? string.Empty;
                OnPropertyChanged(nameof(Usuario));
            }
        }

        public string Contrasena
        {
            get => _contrasena;
            set
            {
                _contrasena = value ?? string.Empty;
                OnPropertyChanged(nameof(Contrasena));
            }
        }

        public string Mensaje
        {
            get => _mensaje;
            set
            {
                _mensaje = value;
                OnPropertyChanged(nameof(Mensaje));
            }
        }

        public bool Ocupado
        {
            get => _ocupado;
            set
            {
                _ocupado = value;
                OnPropertyChanged(nameof(Ocupado));
                OnPropertyChanged(nameof(PuedeIngresar));
            }
        }

        public bool PuedeIngresar => !Ocupado;

        public Command IngresarCommand { get; }

        public AccesoViewModel()
        {
            IngresarCommand = new Command(
                async () => await IngresarAsync());
        }

        // Comprobamos el usuario y la contraseña.
        private async Task IngresarAsync()
        {
            if (Ocupado)
                return;

            if (string.IsNullOrWhiteSpace(Usuario) ||
                string.IsNullOrWhiteSpace(Contrasena))
            {
                Mensaje = "Escribe tu usuario y contraseña.";
                return;
            }

            Ocupado = true;
            Mensaje = "Comprobando usuario...";

            try
            {
                // Enviamos los datos a la API.
                RespuestaAcceso cuenta = await _servicio.IngresarAsync(
                    Usuario, Contrasena);

                // Revisamos que la sesión siga activa.
                bool sesionValida = await _servicio.SesionActivaAsync();

                if (!sesionValida)
                {
                    Mensaje = "No se pudo conservar la sesión.";
                    return;
                }

                // Mostramos el nombre y el rol del usuario.
                Mensaje = $"Bienvenido, {cuenta.Nombre}. Rol: {cuenta.Rol}";

                // Limpiamos la contraseña del formulario.
                Contrasena = string.Empty;

                // Abrimos el menú principal.
                await Shell.Current.GoToAsync("//MenuPrincipalPage");
            }
            catch (UnauthorizedAccessException)
            {
                Mensaje = "Usuario o contraseña incorrectos.";
            }
            catch (HttpRequestException)
            {
                Mensaje = "No se pudo conectar con el servidor.";
            }
            catch (Exception)
            {
                Mensaje = "Ocurrió un problema al iniciar sesión.";
            }
            finally
            {
                Ocupado = false;
            }
        }
    }
}