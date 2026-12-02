
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using BibliotecaTecnologica.Dominio.Modelos;
using BibliotecaTecnologica.Modelos;
using BibliotecaTecnologica.Servicios;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace BibliotecaTecnologica.ViewModels
{
    public class ReportesViewModel : ViewModelBase
    {
        private readonly ServicioReportes _servicio = new();

        private string _mensaje = string.Empty;
        private bool _ocupado;
        private bool _mostrarInventario = true;

        // Datos para la actualización con hilos.
        private CancellationTokenSource? _cancelacion;
        private bool _procesando;
        private double _progreso;
        private string _mensajeProceso =
            "Presiona Actualizar reportes para comenzar.";

        // Listas que mostramos en la pantalla.
        public ObservableCollection<ReporteInventarioItem> Inventario
            { get; } = new();

        public ObservableCollection<ReportePrestamoItem> Prestamos
            { get; } = new();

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
                OnPropertyChanged(nameof(PuedeProcesar));
            }
        }

        public bool MostrarInventario
        {
            get => _mostrarInventario;
            set
            {
                _mostrarInventario = value;
                OnPropertyChanged(nameof(MostrarInventario));
                OnPropertyChanged(nameof(MostrarPrestamos));
            }
        }

        public bool MostrarPrestamos => !MostrarInventario;

        // Indicamos cuando hay una revisión en proceso.
        public bool Procesando
        {
            get => _procesando;
            set
            {
                _procesando = value;
                OnPropertyChanged(nameof(Procesando));
                OnPropertyChanged(nameof(PuedeProcesar));
                OnPropertyChanged(nameof(PuedeCancelar));
            }
        }

        public bool PuedeProcesar => !Procesando && !Ocupado;
        public bool PuedeCancelar => Procesando;

        // El progreso va de 0 a 1.
        public double Progreso
        {
            get => _progreso;
            set
            {
                _progreso = value;
                OnPropertyChanged(nameof(Progreso));
                OnPropertyChanged(nameof(PorcentajeTexto));
            }
        }

        public string PorcentajeTexto =>
            $"{Progreso * 100:0}%";

        public string MensajeProceso
        {
            get => _mensajeProceso;
            set
            {
                _mensajeProceso = value;
                OnPropertyChanged(nameof(MensajeProceso));
            }
        }

        public Command VerInventarioCommand { get; }
        public Command VerPrestamosCommand { get; }

        public Command ProcesarCommand { get; }
        public Command CancelarCommand { get; }

        public ReportesViewModel()
        {
            // Cambiamos entre los dos reportes.
            VerInventarioCommand = new Command(() =>
            {
                MostrarInventario = true;
            });

            VerPrestamosCommand = new Command(() =>
            {
                MostrarInventario = false;
            });

            // Un solo comando para actualizar y revisar.
            ProcesarCommand = new Command(
                async () => await ProcesarAsync());

            CancelarCommand = new Command(CancelarProceso);
        }

        // Cargamos los reportes al abrir la pantalla.
        public async Task CargarAsync()
        {
            if (Ocupado || Procesando)
                return;

            Ocupado = true;
            Mensaje = "Consultando reportes...";

            try
            {
                var inventario =
                    await _servicio.ObtenerInventarioAsync();

                var prestamos =
                    await _servicio.ObtenerPrestamosAsync();

                Inventario.Clear();

                foreach (var equipo in inventario)
                {
                    Inventario.Add(equipo);
                }

                Prestamos.Clear();

                foreach (var prestamo in prestamos)
                {
                    Prestamos.Add(prestamo);
                }

                Mensaje = $"Equipos: {Inventario.Count} | " +
                          $"Préstamos: {Prestamos.Count}";
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudieron cargar los reportes: " +
                          ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }

        // Actualizamos los reportes y revisamos el inventario con hilos.
        private async Task ProcesarAsync()
        {
            if (Procesando || Ocupado)
                return;

            _cancelacion = new CancellationTokenSource();
            CancellationToken token = _cancelacion.Token;

            Procesando = true;
            Progreso = 0;
            MensajeProceso = "Consultando SQL Server...";

            try
            {
                // Primero obtenemos los datos reales.
                var equipos =
                    await _servicio.ObtenerInventarioAsync();

                var prestamos =
                    await _servicio.ObtenerPrestamosAsync();

                token.ThrowIfCancellationRequested();

                // Variables que compartirán los hilos.
                int pasosCompletados = 0;
                int totalPasos = 120;
                int[] incidencias = new int[equipos.Count];

                // Recibimos el avance y actualizamos la barra.
                IProgress<double> notificaciones =
                    new Progress<double>(avance =>
                    {
                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            if (Procesando &&
                                !token.IsCancellationRequested)
                            {
                                Progreso = Math.Max(
                                    Progreso, avance);
                            }
                        });
                    });

                MensajeProceso = "Revisando inventario...";

                // Hacemos el trabajo en segundo plano.
                if (equipos.Count > 0)
                {
                    await Task.Run(() =>
                    {
                        var opciones = new ParallelOptions
                        {
                            CancellationToken = token,
                            MaxDegreeOfParallelism = 3
                        };

                        // Repartimos la revisión entre varios hilos.
                        Parallel.For(0, totalPasos, opciones, paso =>
                        {
                            token.ThrowIfCancellationRequested();

                            int indice = paso % equipos.Count;
                            var equipo = equipos[indice];

                            // Revisamos si faltan datos básicos.
                            bool incompleto =
                                string.IsNullOrWhiteSpace(equipo.Nombre) ||
                                string.IsNullOrWhiteSpace(equipo.Tipo);

                            if (incompleto)
                            {
                                // Protegemos este dato compartido.
                                Interlocked.Exchange(
                                    ref incidencias[indice], 1);
                            }

                            // Pausa para demostrar el progreso.
                            Thread.Sleep(120);

                            token.ThrowIfCancellationRequested();

                            // Sumamos un paso sin conflictos entre hilos.
                            int actual = Interlocked.Increment(
                                ref pasosCompletados);

                            notificaciones.Report(
                                (double)actual / totalPasos);
                        });

                    }, token);
                }

                token.ThrowIfCancellationRequested();

                // Calculamos el resumen del inventario.
                int disponibles = equipos.Count(e =>
                    e.Estado == EstadoEquipo.Disponible);

                int prestados = equipos.Count(e =>
                    e.Estado == EstadoEquipo.Prestado);

                int mantenimiento = equipos.Count(e =>
                    e.Estado == EstadoEquipo.Mantenimiento);

                int problemas = incidencias.Count(i => i == 1);

                // Actualizamos las listas desde el hilo principal.
                await MainThread.InvokeOnMainThreadAsync(() =>
                {
                    Inventario.Clear();

                    foreach (var equipo in equipos)
                    {
                        Inventario.Add(equipo);
                    }

                    Prestamos.Clear();

                    foreach (var prestamo in prestamos)
                    {
                        Prestamos.Add(prestamo);
                    }

                    Mensaje = $"Equipos: {Inventario.Count} | " +
                              $"Préstamos: {Prestamos.Count}";

                    Progreso = 1;

                    MensajeProceso =
                        $"Reportes actualizados correctamente. " +
                        $"Disponibles: {disponibles}. " +
                        $"Prestados: {prestados}. " +
                        $"Mantenimiento: {mantenimiento}. " +
                        $"Datos incompletos: {problemas}.";
                });
            }
            catch (OperationCanceledException)
            {
                MensajeProceso = "Actualización cancelada.";
            }
            catch (Exception ex)
            {
                MensajeProceso =
                    "No se pudieron actualizar los reportes: " +
                    ex.Message;
            }
            finally
            {
                Procesando = false;

                _cancelacion?.Dispose();
                _cancelacion = null;
            }
        }

        // Cancelamos la revisión cuando el usuario lo solicite.
        private void CancelarProceso()
        {
            if (!Procesando)
                return;

            MensajeProceso = "Cancelando revisión...";

            _cancelacion?.Cancel();
        }
    }
}
