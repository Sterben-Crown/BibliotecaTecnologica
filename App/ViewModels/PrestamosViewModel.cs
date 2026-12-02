
using System.Collections.ObjectModel;
using BibliotecaTecnologica.Modelos;
using BibliotecaTecnologica.Servicios;
using Microsoft.Maui.Controls;

namespace BibliotecaTecnologica.ViewModels
{
    public class PrestamosViewModel : ViewModelBase
    {
        private readonly ServicioPrestamos _servicio = new();

        private EquipoInventario? _equipoSeleccionado;
        private PrestatarioItem? _prestatarioSeleccionado;

        private DateTime? _fechaLimite = DateTime.Today.AddDays(1);
        private string _observaciones = string.Empty;
        private string _mensaje = string.Empty;
        private bool _ocupado;

        public ObservableCollection<EquipoInventario> EquiposDisponibles
            { get; } = new();

        public ObservableCollection<PrestatarioItem> PrestatariosActivos
            { get; } = new();

        public ObservableCollection<PrestamoItem> Prestamos
            { get; } = new();

        public EquipoInventario? EquipoSeleccionado
        {
            get => _equipoSeleccionado;
            set
            {
                _equipoSeleccionado = value;
                OnPropertyChanged(nameof(EquipoSeleccionado));
            }
        }

        public PrestatarioItem? PrestatarioSeleccionado
        {
            get => _prestatarioSeleccionado;
            set
            {
                _prestatarioSeleccionado = value;
                OnPropertyChanged(nameof(PrestatarioSeleccionado));
            }
        }

        public DateTime? FechaLimite
        {
            get => _fechaLimite;
            set
            {
                _fechaLimite = value;
                OnPropertyChanged(nameof(FechaLimite));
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
            }
        }

        public bool PuedeGuardar => !Ocupado;

        public Command CargarCommand { get; }
        public Command RegistrarCommand { get; }

        public PrestamosViewModel()
        {
            CargarCommand = new Command(
                async () => await CargarAsync());

            RegistrarCommand = new Command(
                async () => await RegistrarAsync());
        }

        // Consultamos nuevamente los datos de SQL Server.
        private async Task ActualizarListasAsync()
        {
            var equipos = await _servicio.ObtenerDisponiblesAsync();
            var alumnos = await _servicio.ObtenerPrestatariosAsync();
            var prestamos = await _servicio.ListarAsync();

            EquipoSeleccionado = null;
            PrestatarioSeleccionado = null;

            EquiposDisponibles.Clear();

            foreach (var equipo in equipos)
            {
                EquiposDisponibles.Add(equipo);
            }

            PrestatariosActivos.Clear();

            foreach (var alumno in alumnos)
            {
                PrestatariosActivos.Add(alumno);
            }

            Prestamos.Clear();

            foreach (var prestamo in prestamos)
            {
                Prestamos.Add(prestamo);
            }
        }

        // Cargamos los préstamos al entrar a la pantalla.
        public async Task CargarAsync()
        {
            if (Ocupado)
                return;

            Ocupado = true;
            Mensaje = "Cargando información...";

            try
            {
                await ActualizarListasAsync();

                Mensaje = $"Préstamos registrados: {Prestamos.Count}";
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudieron consultar los préstamos: " +
                    ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }

        // Registramos un préstamo nuevo.
        private async Task RegistrarAsync()
        {
            if (Ocupado)
                return;

            if (EquipoSeleccionado == null)
            {
                Mensaje = "Selecciona un equipo disponible.";
                return;
            }

            if (PrestatarioSeleccionado == null)
            {
                Mensaje = "Selecciona un prestatario.";
                return;
            }

            if (!FechaLimite.HasValue)
            {
                Mensaje = "Selecciona la fecha límite.";
                return;
            }

            DateTime fecha = FechaLimite.Value.Date
                .AddHours(23).AddMinutes(59);

            if (fecha <= DateTime.Now)
            {
                Mensaje = "La fecha de devolución debe ser futura.";
                return;
            }

            DateTimeOffset limite = new DateTimeOffset(
                DateTime.SpecifyKind(fecha, DateTimeKind.Unspecified));

            Ocupado = true;
            Mensaje = "Registrando préstamo...";

            try
            {
                await _servicio.RegistrarAsync(
                    EquipoSeleccionado.Id,
                    PrestatarioSeleccionado.Id,
                    limite,
                    Observaciones.Trim());

                await ActualizarListasAsync();

                FechaLimite = DateTime.Today.AddDays(1);
                Observaciones = string.Empty;

                Mensaje = "Préstamo registrado correctamente.";
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }

        // Recibimos un equipo y actualizamos su préstamo.
        public async Task DevolverAsync(int prestamoId)
        {
            if (Ocupado)
                return;

            Ocupado = true;
            Mensaje = "Registrando devolución...";

            try
            {
                // Pedimos al servidor que registre la devolución.
                await _servicio.DevolverAsync(prestamoId);

                // Actualizamos los equipos disponibles y el historial.
                await ActualizarListasAsync();

                Mensaje = "Devolución registrada correctamente.";
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudo devolver el equipo: " + ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }
    }
}
