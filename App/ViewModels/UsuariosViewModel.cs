
using System.Collections.ObjectModel;
using BibliotecaTecnologica.Modelos;
using BibliotecaTecnologica.Servicios;
using Microsoft.Maui.Controls;

namespace BibliotecaTecnologica.ViewModels
{
    public class UsuariosViewModel : ViewModelBase
    {
        private readonly ServicioUsuarios _servicio = new();

        private int _idActual;
        private string _nombre = string.Empty;
        private string _nombreUsuario = string.Empty;
        private string _contrasena = string.Empty;
        private string _rol = "Operador";
        private string _mensaje = string.Empty;

        private bool _activo = true;
        private bool _ocupado;
        private UsuarioItem? _seleccionado;

        public ObservableCollection<UsuarioItem> Usuarios
            { get; } = new();

        public ObservableCollection<string> Roles
            { get; } = new()
        {
            "Operador",
            "Administrador"
        };

        public string TituloFormulario =>
            _idActual == 0 ? "Registrar usuario" : "Editar usuario";

        public bool PuedeCambiarActivo => _idActual > 0 && !Ocupado;

        public bool PuedeGuardar => !Ocupado;

        public string Nombre
        {
            get => _nombre;
            set
            {
                _nombre = value ?? string.Empty;
                OnPropertyChanged(nameof(Nombre));
            }
        }

        public string NombreUsuario
        {
            get => _nombreUsuario;
            set
            {
                _nombreUsuario = value ?? string.Empty;
                OnPropertyChanged(nameof(NombreUsuario));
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

        public string Rol
        {
            get => _rol;
            set
            {
                _rol = value ?? "Operador";
                OnPropertyChanged(nameof(Rol));
            }
        }

        public bool Activo
        {
            get => _activo;
            set
            {
                _activo = value;
                OnPropertyChanged(nameof(Activo));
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
                OnPropertyChanged(nameof(PuedeCambiarActivo));
            }
        }

        // Cuando seleccionamos una cuenta, llenamos el formulario.
        public UsuarioItem? Seleccionado
        {
            get => _seleccionado;
            set
            {
                if (_seleccionado == value)
                    return;

                _seleccionado = value;
                OnPropertyChanged(nameof(Seleccionado));

                if (value != null)
                {
                    _idActual = value.Id;

                    Nombre = value.Nombre;
                    NombreUsuario = value.NombreUsuario;
                    Rol = value.Rol;
                    Activo = value.Activo;

                    // Nunca mostramos la contraseña guardada.
                    Contrasena = string.Empty;

                    OnPropertyChanged(nameof(TituloFormulario));
                    OnPropertyChanged(nameof(PuedeCambiarActivo));
                }
            }
        }

        public Command NuevoCommand { get; }
        public Command GuardarCommand { get; }
        public Command ActualizarCommand { get; }

        public UsuariosViewModel()
        {
            NuevoCommand = new Command(Nuevo);

            GuardarCommand = new Command(
                async () => await GuardarAsync());

            ActualizarCommand = new Command(
                async () => await CargarAsync());
        }

        // Limpiamos los campos para registrar otra cuenta.
        private void Nuevo()
        {
            _idActual = 0;

            _seleccionado = null;
            OnPropertyChanged(nameof(Seleccionado));

            Nombre = string.Empty;
            NombreUsuario = string.Empty;
            Contrasena = string.Empty;
            Rol = "Operador";
            Activo = true;

            OnPropertyChanged(nameof(TituloFormulario));
            OnPropertyChanged(nameof(PuedeCambiarActivo));
        }

        // Consultamos nuevamente las cuentas registradas.
        private async Task ActualizarListaAsync()
        {
            List<UsuarioItem> lista = await _servicio.ListarAsync();

            Usuarios.Clear();

            foreach (UsuarioItem usuario in lista)
            {
                Usuarios.Add(usuario);
            }
        }

        public async Task CargarAsync()
        {
            if (Ocupado)
                return;

            Ocupado = true;
            Mensaje = "Consultando usuarios...";

            try
            {
                await ActualizarListaAsync();

                Mensaje = $"Usuarios registrados: {Usuarios.Count}";
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudo cargar la lista: " + ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }

        // Registramos o modificamos una cuenta.
        private async Task GuardarAsync()
        {
            if (Ocupado)
                return;

            if (string.IsNullOrWhiteSpace(Nombre) ||
                string.IsNullOrWhiteSpace(NombreUsuario))
            {
                Mensaje = "Escribe el nombre y usuario.";
                return;
            }

            if (_idActual == 0 && string.IsNullOrEmpty(Contrasena))
            {
                Mensaje = "Escribe una contraseña para el nuevo usuario.";
                return;
            }

            if (!string.IsNullOrEmpty(Contrasena) &&
                (string.IsNullOrWhiteSpace(Contrasena) ||
                 Contrasena.Length < 8 ||
                 Contrasena.Length > 128))
            {
                Mensaje = "La contraseña debe tener entre 8 y 128 caracteres.";
                return;
            }

            Ocupado = true;
            Mensaje = "Guardando usuario...";

            try
            {
                UsuarioItem usuario = new UsuarioItem
                {
                    Id = _idActual,
                    Nombre = Nombre.Trim(),
                    NombreUsuario = NombreUsuario.Trim(),
                    Rol = Rol,
                    Activo = Activo
                };

                await _servicio.GuardarAsync(usuario, Contrasena);

                // Limpiamos la contraseña después de guardar.
                Contrasena = string.Empty;

                await ActualizarListaAsync();

                Nuevo();

                Mensaje = "Usuario guardado correctamente.";
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudo guardar: " + ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }
    }
}
