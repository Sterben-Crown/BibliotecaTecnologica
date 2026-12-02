using System.Net.Http.Json;
using BibliotecaTecnologica.Dominio.Modelos;
using BibliotecaTecnologica.Modelos;

namespace BibliotecaTecnologica.Servicios
{
    public class ServicioPrestamos
    {
        // Buscamos los equipos disponibles.
        public async Task<List<EquipoInventario>> ObtenerDisponiblesAsync()
        {
            var equipos = await ClienteApi.Http
                .GetFromJsonAsync<List<EquipoInventario>>("api/equipos");

            return (equipos ?? new List<EquipoInventario>())
                .Where(e => e.Estado == EstadoEquipo.Disponible)
                .ToList();
        }

        // Buscamos los alumnos activos.
        public async Task<List<PrestatarioItem>> ObtenerPrestatariosAsync()
        {
            var alumnos = await ClienteApi.Http
                .GetFromJsonAsync<List<PrestatarioItem>>("api/prestatarios");

            return (alumnos ?? new List<PrestatarioItem>())
                .Where(a => a.Activo)
                .ToList();
        }

        // Consultamos el historial de préstamos.
        public async Task<List<PrestamoItem>> ListarAsync()
        {
            var prestamos = await ClienteApi.Http
                .GetFromJsonAsync<List<PrestamoItem>>("api/prestamos");

            return prestamos ?? new List<PrestamoItem>();
        }

        // Registramos la entrega de un equipo.
        public async Task RegistrarAsync(
            int equipoId,
            int prestatarioId,
            DateTimeOffset fechaLimite,
            string observaciones)
        {
            var datos = new
            {
                equipoId,
                prestatarioId,
                fechaLimite,
                observaciones
            };

            using var respuesta = await ClienteApi.Http.PostAsJsonAsync(
                "api/prestamos", datos);

            if (!respuesta.IsSuccessStatusCode)
            {
                string error = await respuesta.Content.ReadAsStringAsync();

                throw new InvalidOperationException(
                    "No se pudo registrar el préstamo: " + error);
            }
        }

        // Registramos la devolución completa del equipo.
        public async Task DevolverAsync(int prestamoId)
        {
            var datos = new
            {
                danado = false,
                observaciones = "Devolución completa desde MAUI"
            };

            using var respuesta = await ClienteApi.Http.PutAsJsonAsync(
                $"api/prestamos/{prestamoId}/devolver",
                datos);

            if (!respuesta.IsSuccessStatusCode)
            {
                string error = await respuesta.Content.ReadAsStringAsync();

                throw new InvalidOperationException(
                    "No se pudo registrar la devolución: " + error);
            }
        }
    }
}