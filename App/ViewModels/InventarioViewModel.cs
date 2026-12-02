using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using BibliotecaTecnologica.Modelos;
using BibliotecaTecnologica.Servicios;
using BibliotecaTecnologica.Utilidades;
using Microsoft.Maui.Controls;

namespace BibliotecaTecnologica.ViewModels
{
    public class InventarioViewModel : ViewModelBase
    {
        private readonly ServicioInventario _servicio = new();
        private readonly Catalogo<EquipoInventario> _catalogo = new();

        private string _buscarId = string.Empty;
        private string _mensaje = string.Empty;
        private bool _ocupado;

        public ObservableCollection<EquipoInventario> Equipos { get; } = new();

        public string BuscarId
        {
            get => _buscarId;
            set
            {
                _buscarId = value ?? string.Empty;
                OnPropertyChanged(nameof(BuscarId));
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
                if (_ocupado == value)
                    return;

                _ocupado = value;
                OnPropertyChanged(nameof(Ocupado));

                // El botón no puede iniciar dos consultas a la vez.
                CargarCommand?.ChangeCanExecute();
            }
        }

        public Command CargarCommand { get; }
        public Command BuscarCommand { get; }
        public Command MostrarTodosCommand { get; }

        public InventarioViewModel()
        {
            CargarCommand = new Command(
                async () => await CargarAsync(), () => !Ocupado);

            BuscarCommand = new Command(BuscarEquipo);

            MostrarTodosCommand = new Command(() =>
            {
                if (!Ocupado)
                    MostrarTodos();
            });
        }

        // Cada actualización vuelve a consultar la API y SQL Server.
        public async Task CargarAsync()
        {
            if (Ocupado)
                return;

            Ocupado = true;
            Mensaje = "Consultando inventario en SQL Server...";

            // Quitamos las tarjetas anteriores; no mostramos datos obsoletos.
            BuscarId = string.Empty;
            Equipos.Clear();
            _catalogo.Cargar(new List<EquipoInventario>());

            // Una consulta sin respuesta no se queda cargando para siempre.
            using var limite = new CancellationTokenSource(
                TimeSpan.FromSeconds(20));

            try
            {
                List<EquipoInventario> equipos =
                    await _servicio.ObtenerEquiposAsync(limite.Token);

                // El servicio ya excluye los equipos dados de baja.
                _catalogo.Cargar(equipos);
                MostrarTodos();

                string hora = DateTime.Now.ToString("HH:mm:ss");

                Mensaje = Equipos.Count == 0
                    ? $"Consulta completada ({hora}): 0 equipos activos."
                    : $"Consulta completada ({hora}): {Equipos.Count} equipo(s) activo(s).";
            }
            catch (OperationCanceledException) when (limite.IsCancellationRequested)
            {
                // No confundimos una falla de conexión con inventario vacío.
                Mensaje = "No se pudo verificar el inventario: " +
                          "la consulta superó 20 segundos. " +
                          "Comprueba que la API y SQL Server respondan.";
            }
            catch (Exception ex)
            {
                Mensaje = "No se pudo verificar el inventario: " +
                          ex.Message;
            }
            finally
            {
                Ocupado = false;
            }
        }

        // Buscamos por ID usando el mismo catálogo genérico.
        private void BuscarEquipo()
        {
            if (Ocupado)
                return;

            if (!int.TryParse(BuscarId, out int id) || id <= 0)
            {
                Mensaje = "Escribe un ID válido.";
                return;
            }

            EquipoInventario? encontrado = _catalogo.Buscar(id);
            Equipos.Clear();

            if (encontrado == null)
            {
                Mensaje = $"No se encontró el equipo con ID {id}.";
                return;
            }

            Equipos.Add(encontrado);
            Mensaje = $"Equipo encontrado: {encontrado.Nombre}";
        }

        // Volvemos a mostrar todo, incluso si la lista está vacía.
        private void MostrarTodos()
        {
            BuscarId = string.Empty;
            Equipos.Clear();

            foreach (EquipoInventario equipo in _catalogo.Elementos)
                Equipos.Add(equipo);

            Mensaje = Equipos.Count == 0
                ? "No hay equipos activos en el inventario."
                : $"Equipos registrados: {Equipos.Count}";
        }
    }
}
