
using System.Collections.ObjectModel;
using BibliotecaTecnologica.Dominio.Modelos;
using BibliotecaTecnologica.Modelos;
using BibliotecaTecnologica.Servicios;

namespace BibliotecaTecnologica.ViewModels
{
    public class DetalleEquipoViewModel : ViewModelBase
    {
        private readonly ServicioInventario _servicio = new();
        private readonly ServicioComponentes _servicioComponentes = new();

        private List<TipoEquipoInventario> _tipos = new();
        private int _id;
        private int _indiceTipo = -1;
        private int _indiceAlmacenamiento = 1;

        private string _nombre = string.Empty;
        private string _numeroSerie = string.Empty;
        private string _ramTexto = string.Empty;
        private string _capacidadTexto = string.Empty;
        private string _modeloPlaca = string.Empty;
        private string _observaciones = string.Empty;
        private string _mensaje = string.Empty;

        private bool _bateriaFunciona = true;
        private bool _incluyePerifericos;
        private bool _ocupado;

        // Campos del formulario de accesorios.
        private int _componenteId;
        private string _componenteNombre = string.Empty;
        private string _componenteModelo = string.Empty;
        private string _cantidadComponenteTexto = "1";
        private bool _componenteObligatorio = true;

        public event EventHandler? Finalizado;

        public ObservableCollection<string> NombresTipos { get; } = new();
        public ObservableCollection<ComponenteEquipoItem> Componentes { get; } = new();

        // Los componentes dependen de que el equipo ya exista en SQL Server.
        public bool EsNuevo => _id == 0;
        public bool TieneEquipoGuardado => _id > 0;
        public bool PuedeGestionarComponentes => _id > 0 && !Ocupado;
        public bool HayComponenteSeleccionado => _componenteId > 0;

        public string TituloComponente => _componenteId == 0
            ? "Agregar componente"
            : "Editar componente";

        public string TextoGuardarComponente => _componenteId == 0
            ? "Agregar componente"
            : "Guardar cambios del componente";

        public string ComponenteNombre
        {
            get => _componenteNombre;
            set
            {
                _componenteNombre = value ?? string.Empty;
                OnPropertyChanged(nameof(ComponenteNombre));
            }
        }

        public string ComponenteModelo
        {
            get => _componenteModelo;
            set
            {
                _componenteModelo = value ?? string.Empty;
                OnPropertyChanged(nameof(ComponenteModelo));
            }
        }

        public string CantidadComponenteTexto
        {
            get => _cantidadComponenteTexto;
            set
            {
                _cantidadComponenteTexto = value ?? string.Empty;
                OnPropertyChanged(nameof(CantidadComponenteTexto));
            }
        }

        public bool ComponenteObligatorio
        {
            get => _componenteObligatorio;
            set
            {
                _componenteObligatorio = value;
                OnPropertyChanged(nameof(ComponenteObligatorio));
            }
        }

        public string Titulo => _id == 0
            ? "Registrar equipo"
            : "Editar equipo";

        public bool PuedeEliminar => _id > 0;
        public bool PuedeElegirTipo => _id == 0;
        public bool PuedeGuardar => !Ocupado;

        // Revisamos qué tipo de equipo seleccionamos.
        private FamiliaEquipo? FamiliaSeleccionada
        {
            get
            {
                if (_indiceTipo < 0 || _indiceTipo >= _tipos.Count)
                    return null;

                return _tipos[_indiceTipo].Familia;
            }
        }

        public bool EsComputadora =>
            FamiliaSeleccionada == FamiliaEquipo.Laptop ||
            FamiliaSeleccionada == FamiliaEquipo.Escritorio;

        public bool EsLaptop =>
            FamiliaSeleccionada == FamiliaEquipo.Laptop;

        public bool EsEscritorio =>
            FamiliaSeleccionada == FamiliaEquipo.Escritorio;

        public bool EsKit =>
            FamiliaSeleccionada == FamiliaEquipo.KitElectronica;

        public bool EsGeneral =>
            FamiliaSeleccionada == FamiliaEquipo.General;

        public int IndiceTipo
        {
            get => _indiceTipo;
            set
            {
                _indiceTipo = value;
                OnPropertyChanged(nameof(IndiceTipo));

                // Actualizamos los campos que se deben mostrar.
                OnPropertyChanged(nameof(EsComputadora));
                OnPropertyChanged(nameof(EsLaptop));
                OnPropertyChanged(nameof(EsEscritorio));
                OnPropertyChanged(nameof(EsKit));
                OnPropertyChanged(nameof(EsGeneral));
            }
        }

        public string Nombre
        {
            get => _nombre;
            set
            {
                _nombre = value ?? string.Empty;
                OnPropertyChanged(nameof(Nombre));
            }
        }

        public string NumeroSerie
        {
            get => _numeroSerie;
            set
            {
                _numeroSerie = value ?? string.Empty;
                OnPropertyChanged(nameof(NumeroSerie));
            }
        }

        public string RamTexto
        {
            get => _ramTexto;
            set
            {
                _ramTexto = value ?? string.Empty;
                OnPropertyChanged(nameof(RamTexto));
            }
        }

        public string CapacidadTexto
        {
            get => _capacidadTexto;
            set
            {
                _capacidadTexto = value ?? string.Empty;
                OnPropertyChanged(nameof(CapacidadTexto));
            }
        }

        public int IndiceAlmacenamiento
        {
            get => _indiceAlmacenamiento;
            set
            {
                _indiceAlmacenamiento = value;
                OnPropertyChanged(nameof(IndiceAlmacenamiento));
            }
        }

        public bool BateriaFunciona
        {
            get => _bateriaFunciona;
            set
            {
                _bateriaFunciona = value;
                OnPropertyChanged(nameof(BateriaFunciona));
            }
        }

        public bool IncluyePerifericos
        {
            get => _incluyePerifericos;
            set
            {
                _incluyePerifericos = value;
                OnPropertyChanged(nameof(IncluyePerifericos));
            }
        }

        public string ModeloPlaca
        {
            get => _modeloPlaca;
            set
            {
                _modeloPlaca = value ?? string.Empty;
                OnPropertyChanged(nameof(ModeloPlaca));
            }
        }

        public string Observaciones
        {
            get => _observaciones;
            set
            {
                _observaciones = value ?? string.Empty;
                OnPropertyChanged(nameof(Observaciones));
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
                OnPropertyChanged(nameof(PuedeGestionarComponentes));
            }
        }

        public Command GuardarCommand { get; }
        public Command GuardarComponenteCommand { get; }
        public Command NuevoComponenteCommand { get; }

        public DetalleEquipoViewModel()
        {
            GuardarCommand = new Command(
                async () => await GuardarAsync());

            GuardarComponenteCommand = new Command(
                async () => await GuardarComponenteAsync());

            NuevoComponenteCommand = new Command(LimpiarComponente);
        }

        // Cargamos los tipos y, si corresponde, los datos del equipo.
        public async Task CargarAsync(int id)
        {
            if (Ocupado)
                return;

            Ocupado = true;
            Mensaje = "Cargando datos...";

            try
            {
                _tipos = await _servicio.ObtenerTiposAsync();
                NombresTipos.Clear();

                foreach (TipoEquipoInventario tipo in _tipos)
                {
                    NombresTipos.Add(tipo.Nombre);
                }

                if (id > 0)
                {
                    EquipoFormulario? equipo =
                        await _servicio.ObtenerEquipoAsync(id);

                    if (equipo == null)
                    {
                        Mensaje = "No se encontró el equipo.";
                        return;
                    }

                    _id = equipo.Id;

                    Nombre = equipo.Nombre;
                    NumeroSerie = equipo.NumeroSerie;

                    RamTexto = equipo.RamGB?.ToString() ?? "";
                    CapacidadTexto =
                        equipo.AlmacenamientoGB?.ToString() ?? "";

                    IndiceAlmacenamiento =
                        equipo.Almacenamiento.HasValue
                            ? (int)equipo.Almacenamiento.Value
                            : 1;

                    BateriaFunciona = equipo.BateriaFunciona ?? true;
                    IncluyePerifericos = equipo.IncluyePerifericos ?? false;
                    ModeloPlaca = equipo.ModeloPlaca ?? "";
                    Observaciones = equipo.Observaciones ?? "";

                    IndiceTipo = _tipos.FindIndex(
                        t => t.Id == equipo.TipoEquipoId);

                    // Consultamos los componentes reales del equipo.
                    await ActualizarComponentesAsync();
                    LimpiarComponente();
                }
                else
                {
                    // Un equipo nuevo todavía no puede tener componentes.
                    _id = 0;
                    Componentes.Clear();
                    LimpiarComponente();
                }

                OnPropertyChanged(nameof(EsNuevo));
                OnPropertyChanged(nameof(TieneEquipoGuardado));
                OnPropertyChanged(nameof(PuedeGestionarComponentes));
                OnPropertyChanged(nameof(Titulo));
                OnPropertyChanged(nameof(PuedeEliminar));
                OnPropertyChanged(nameof(PuedeElegirTipo));

                Mensaje = string.Empty;
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudieron cargar los datos: " + ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }

        // Revisamos el formulario y guardamos en SQL mediante la API.
        private async Task GuardarAsync()
        {
            if (Ocupado)
                return;

            if (IndiceTipo < 0 || IndiceTipo >= _tipos.Count)
            {
                Mensaje = "Selecciona un tipo de equipo.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Nombre))
            {
                Mensaje = "Escribe el nombre del equipo.";
                return;
            }

            TipoEquipoInventario tipo = _tipos[IndiceTipo];

            if (_id == 0 && !tipo.Activo)
            {
                Mensaje = "Ese tipo de equipo está desactivado.";
                return;
            }

            EquipoFormulario equipo = new EquipoFormulario
            {
                Id = _id,
                TipoEquipoId = tipo.Id,
                Nombre = Nombre.Trim(),
                NumeroSerie = NumeroSerie.Trim()
            };

            // Las computadoras necesitan RAM y almacenamiento.
            if (EsComputadora)
            {
                if (!int.TryParse(RamTexto, out int ram) || ram <= 0)
                {
                    Mensaje = "Escribe una cantidad válida de RAM.";
                    return;
                }

                if (!int.TryParse(CapacidadTexto, out int capacidad) ||
                    capacidad <= 0)
                {
                    Mensaje = "Escribe una capacidad válida.";
                    return;
                }

                if (IndiceAlmacenamiento < 0 ||
                    IndiceAlmacenamiento > 2)
                {
                    Mensaje = "Selecciona el almacenamiento.";
                    return;
                }

                equipo.RamGB = ram;
                equipo.AlmacenamientoGB = capacidad;
                equipo.Almacenamiento =
                    (TipoAlmacenamiento)IndiceAlmacenamiento;

                if (EsLaptop)
                    equipo.BateriaFunciona = BateriaFunciona;

                if (EsEscritorio)
                    equipo.IncluyePerifericos = IncluyePerifericos;
            }

            if (EsKit)
            {
                equipo.ModeloPlaca = ModeloPlaca;
            }

            if (EsGeneral)
            {
                equipo.Observaciones = Observaciones;
            }

            Ocupado = true;
            Mensaje = "Guardando equipo...";
            bool guardado = false;

            try
            {
                await _servicio.GuardarEquipoAsync(equipo);

                Mensaje = "Equipo guardado correctamente.";
                guardado = true;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
            finally
            {
                Ocupado = false;
            }

            if (guardado)
                Finalizado?.Invoke(this, EventArgs.Empty);
        }

        // Consultamos las piezas registradas para este equipo.
        private async Task ActualizarComponentesAsync()
        {
            List<ComponenteEquipoItem> lista =
                await _servicioComponentes.ListarAsync(_id);

            Componentes.Clear();

            foreach (ComponenteEquipoItem componente in lista)
                Componentes.Add(componente);
        }

        // Al pulsar Editar de una pieza cargamos sus datos en el formulario.
        public void EditarComponente(ComponenteEquipoItem componente)
        {
            if (Ocupado || _id <= 0 || componente.EquipoId != _id)
                return;

            _componenteId = componente.Id;
            ComponenteNombre = componente.Nombre;
            ComponenteModelo = componente.Modelo;
            CantidadComponenteTexto = componente.CantidadEsperada.ToString();
            ComponenteObligatorio = componente.Obligatorio;

            OnPropertyChanged(nameof(HayComponenteSeleccionado));
            OnPropertyChanged(nameof(TituloComponente));
            OnPropertyChanged(nameof(TextoGuardarComponente));
            Mensaje = $"Editando componente: {componente.Nombre}";
        }

        // Volvemos al modo de registro de un componente nuevo.
        private void LimpiarComponente()
        {
            _componenteId = 0;
            ComponenteNombre = string.Empty;
            ComponenteModelo = string.Empty;
            CantidadComponenteTexto = "1";
            ComponenteObligatorio = true;

            OnPropertyChanged(nameof(HayComponenteSeleccionado));
            OnPropertyChanged(nameof(TituloComponente));
            OnPropertyChanged(nameof(TextoGuardarComponente));
        }

        // Registramos o actualizamos una pieza en SQL Server.
        private async Task GuardarComponenteAsync()
        {
            if (Ocupado || _id <= 0)
                return;

            string nombre = ComponenteNombre.Trim();
            string modelo = ComponenteModelo.Trim();

            if (nombre.Length == 0 || nombre.Length > 100)
            {
                Mensaje = "El nombre del componente es obligatorio (máximo 100 caracteres).";
                return;
            }

            if (modelo.Length > 100)
            {
                Mensaje = "El modelo admite como máximo 100 caracteres.";
                return;
            }

            if (!int.TryParse(CantidadComponenteTexto, out int cantidad) ||
                cantidad <= 0)
            {
                Mensaje = "La cantidad esperada debe ser mayor que cero.";
                return;
            }

            bool actualizando = _componenteId > 0;
            Ocupado = true;
            Mensaje = "Guardando componente...";

            try
            {
                ComponenteEquipoItem componente = new()
                {
                    Id = _componenteId,
                    EquipoId = _id,
                    Nombre = nombre,
                    Modelo = modelo,
                    CantidadEsperada = cantidad,
                    Obligatorio = ComponenteObligatorio
                };

                await _servicioComponentes.GuardarAsync(componente);
                await ActualizarComponentesAsync();
                LimpiarComponente();

                Mensaje = actualizando
                    ? "Componente actualizado correctamente."
                    : "Componente registrado correctamente.";
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudo guardar el componente: " + ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }

        // Eliminamos únicamente si el servidor lo permite.
        public async Task EliminarComponenteAsync()
        {
            if (Ocupado || _id <= 0 || _componenteId <= 0)
                return;

            Ocupado = true;
            Mensaje = "Eliminando componente...";

            try
            {
                await _servicioComponentes.EliminarAsync(_componenteId);
                await ActualizarComponentesAsync();
                LimpiarComponente();

                Mensaje = "Componente eliminado correctamente.";
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudo eliminar el componente: " + ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }

        // Eliminamos un equipo que no tenga historial relacionado.
        public async Task EliminarAsync()
        {
            if (Ocupado || _id <= 0)
                return;

            Ocupado = true;
            bool eliminado = false;

            try
            {
                await _servicio.EliminarEquipoAsync(_id);

                Mensaje = "Equipo eliminado.";
                eliminado = true;
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
            finally
            {
                Ocupado = false;
            }

            if (eliminado)
                Finalizado?.Invoke(this, EventArgs.Empty);
        }
    }
}
