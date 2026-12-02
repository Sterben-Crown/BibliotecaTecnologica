
using System.Collections.ObjectModel;
using BibliotecaTecnologica.Modelos;
using BibliotecaTecnologica.Servicios;
using BibliotecaTecnologica.Utilidades;

namespace BibliotecaTecnologica.ViewModels
{
    public class PrestatariosViewModel : ViewModelBase
    {
        private readonly ServicioPrestatarios _servicio = new();

        // Usamos el mismo catálogo genérico que en inventario.
        private readonly Catalogo<PrestatarioItem> _catalogo = new();

        private int _idActual;
        private string _nombre = string.Empty;
        private string _numeroControl = string.Empty;
        private string _buscarId = string.Empty;
        private string _mensaje = string.Empty;

        private bool _activo = true;
        private bool _ocupado;
        private PrestatarioItem? _seleccionado;

        public ObservableCollection<PrestatarioItem> Prestatarios
            { get; } = new();

        public string BuscarId
        {
            get => _buscarId;
            set
            {
                _buscarId = value ?? string.Empty;
                OnPropertyChanged(nameof(BuscarId));
            }
        }

        public string TituloFormulario =>
            _idActual == 0 ? "Registrar alumno" : "Editar alumno";

        public bool PuedeEliminar => _idActual > 0;

        public bool PuedeGuardar => !Ocupado;

        public int Total => Prestatarios.Count;

        public string Nombre
        {
            get => _nombre;
            set
            {
                _nombre = value ?? string.Empty;
                OnPropertyChanged(nameof(Nombre));
            }
        }

        public string NumeroControl
        {
            get => _numeroControl;
            set
            {
                _numeroControl = value ?? string.Empty;
                OnPropertyChanged(nameof(NumeroControl));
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
            }
        }

        // Al seleccionar un alumno mostramos sus datos.
        public PrestatarioItem? Seleccionado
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
                    NumeroControl = value.NumeroControl;
                    Activo = value.Activo;

                    OnPropertyChanged(nameof(TituloFormulario));
                    OnPropertyChanged(nameof(PuedeEliminar));
                }
            }
        }

        public Command NuevoCommand { get; }
        public Command GuardarCommand { get; }
        public Command ActualizarCommand { get; }

        public Command BuscarCommand { get; }
        public Command MostrarTodosCommand { get; }

        public PrestatariosViewModel()
        {
            NuevoCommand = new Command(Nuevo);

            GuardarCommand = new Command(
                async () => await GuardarAsync());

            ActualizarCommand = new Command(
                async () => await CargarAsync());

            BuscarCommand = new Command(BuscarAlumno);

            MostrarTodosCommand = new Command(MostrarTodos);
        }

        // Limpiamos el formulario.
        private void Nuevo()
        {
            _idActual = 0;

            _seleccionado = null;
            OnPropertyChanged(nameof(Seleccionado));

            Nombre = string.Empty;
            NumeroControl = string.Empty;
            Activo = true;

            OnPropertyChanged(nameof(TituloFormulario));
            OnPropertyChanged(nameof(PuedeEliminar));
        }

        // Consultamos SQL y guardamos los alumnos en el catálogo.
        private async Task ActualizarListaAsync()
        {
            List<PrestatarioItem> lista = await _servicio.ListarAsync();

            _catalogo.Cargar(lista);
        }

        // Volvemos a mostrar todos los alumnos.
        private void MostrarTodos()
        {
            if (Ocupado && _catalogo.Elementos.Count == 0)
                return;

            BuscarId = string.Empty;
            Nuevo();

            Prestatarios.Clear();

            foreach (PrestatarioItem alumno in _catalogo.Elementos)
            {
                Prestatarios.Add(alumno);
            }

            OnPropertyChanged(nameof(Total));

            Mensaje = $"Alumnos registrados: {Total}";
        }

        // Buscamos un alumno usando el método genérico.
        private void BuscarAlumno()
        {
            if (Ocupado)
                return;

            if (!int.TryParse(BuscarId, out int id) || id <= 0)
            {
                Mensaje = "Escribe un ID válido.";
                return;
            }

            // Este método utiliza BuscarPorId<T>.
            PrestatarioItem? encontrado = _catalogo.Buscar(id);

            Nuevo();
            Prestatarios.Clear();

            if (encontrado == null)
            {
                Mensaje = $"No se encontró el alumno con ID {id}.";
            }
            else
            {
                Prestatarios.Add(encontrado);
                Mensaje = $"Alumno encontrado: {encontrado.Nombre}";
            }

            OnPropertyChanged(nameof(Total));
        }

        // Cargamos los alumnos al entrar a la pantalla.
        public async Task CargarAsync()
        {
            if (Ocupado)
                return;

            Ocupado = true;
            Mensaje = "Consultando alumnos...";

            try
            {
                await ActualizarListaAsync();

                MostrarTodos();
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

        // Guardamos un alumno nuevo o modificamos uno existente.
        private async Task GuardarAsync()
        {
            if (Ocupado)
                return;

            if (string.IsNullOrWhiteSpace(Nombre) ||
                string.IsNullOrWhiteSpace(NumeroControl))
            {
                Mensaje = "Escribe el nombre y número de control.";
                return;
            }

            Ocupado = true;

            try
            {
                PrestatarioItem alumno = new PrestatarioItem
                {
                    Id = _idActual,
                    Nombre = Nombre.Trim(),
                    NumeroControl = NumeroControl.Trim(),
                    Activo = Activo
                };

                await _servicio.GuardarAsync(alumno);

                // Consultamos nuevamente los registros.
                await ActualizarListaAsync();

                MostrarTodos();

                Mensaje = "Alumno guardado correctamente.";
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

        // Eliminamos un alumno que no tenga préstamos relacionados.
        public async Task EliminarAsync()
        {
            if (Ocupado || _idActual <= 0)
                return;

            Ocupado = true;

            try
            {
                await _servicio.EliminarAsync(_idActual);

                await ActualizarListaAsync();

                MostrarTodos();

                Mensaje = "Alumno eliminado.";
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudo eliminar: " + ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }
    }
}
