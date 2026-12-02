using BibliotecaTecnologica.Servicios;
using Microsoft.Maui.Controls;

namespace BibliotecaTecnologica.ViewModels
{
    public class ConfiguracionInicialViewModel : ViewModelBase
    {
        private readonly ServicioConfiguracionInicial _servicio = new();

        private string _nombre = string.Empty;
        private string _usuario = string.Empty;
        private string _contrasena = string.Empty;
        private string _confirmarContrasena = string.Empty;
        private string _mensaje = string.Empty;
        private bool _ocupado;

        public event EventHandler? AdministradorCreado;

        public string Nombre
        {
            get => _nombre;
            set
            {
                _nombre = value;
                OnPropertyChanged(nameof(Nombre));
            }
        }

        public string Usuario
        {
            get => _usuario;
            set
            {
                _usuario = value;
                OnPropertyChanged(nameof(Usuario));
            }
        }

        public string Contrasena
        {
            get => _contrasena;
            set
            {
                _contrasena = value;
                OnPropertyChanged(nameof(Contrasena));
            }
        }

        public string ConfirmarContrasena
        {
            get => _confirmarContrasena;
            set
            {
                _confirmarContrasena = value;
                OnPropertyChanged(nameof(ConfirmarContrasena));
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
                OnPropertyChanged(nameof(PuedeGuardar));
            }
        }

        public bool PuedeGuardar => !Ocupado;

        public Command CrearAdministradorCommand { get; }

        public ConfiguracionInicialViewModel()
        {
            CrearAdministradorCommand =
                new Command(async () => await CrearAdministradorAsync());
        }

        // Revisamos los datos antes de enviarlos a la API.
        private async Task CrearAdministradorAsync()
        {
            if (Ocupado)
                return;

            if (string.IsNullOrWhiteSpace(Nombre) ||
                string.IsNullOrWhiteSpace(Usuario))
            {
                Mensaje = "Escribe tu nombre y usuario.";
                return;
            }

            if (Contrasena.Length < 8 ||
                Contrasena.Length > 128)
            {
                Mensaje = "La contraseña debe tener entre 8 y 128 caracteres.";
                return;
            }

            if (Contrasena != ConfirmarContrasena)
            {
                Mensaje = "Las contraseñas no coinciden.";
                return;
            }

            Ocupado = true;
            bool creado = false;

            try
            {
                // Pedimos a la API que cree la primera cuenta.
                string? error = await _servicio.CrearAdministradorAsync(
                    Nombre, Usuario, Contrasena, ConfirmarContrasena);

                if (error == null)
                {
                    Contrasena = string.Empty;
                    ConfirmarContrasena = string.Empty;

                    Mensaje = "Administrador creado correctamente.";
                    creado = true;
                }
                else
                {
                    Mensaje = error;
                }
            }
            catch (Exception)
            {
                Mensaje = "No se pudo conectar con el servidor.";
            }
            finally
            {
                Ocupado = false;
            }

            if (creado)
            {
                AdministradorCreado?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}