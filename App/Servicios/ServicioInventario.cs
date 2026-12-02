using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using BibliotecaTecnologica.Dominio.Modelos;
using BibliotecaTecnologica.Modelos;

namespace BibliotecaTecnologica.Servicios
{
    // Información necesaria para advertir qué hará el botón Eliminar.
    public sealed class PrevisualizacionEliminacionEquipo
    {
        public string Nombre { get; set; } = string.Empty;
        public bool TieneHistorial { get; set; }
        public int TotalPrestamos { get; set; }
        public bool TienePrestamoActivo { get; set; }
        public bool YaEstaDeBaja { get; set; }
        public int TotalComponentes { get; set; }
    }

    public class ServicioInventario
    {
        // Consultamos los tipos de equipo registrados.
        public async Task<List<TipoEquipoInventario>> ObtenerTiposAsync(
            CancellationToken cancelacion = default)
        {
            var tipos = await ClienteApi.Http
                .GetFromJsonAsync<List<TipoEquipoInventario>>(
                    "api/tipos-equipo", cancelacion);

            return tipos ?? new List<TipoEquipoInventario>();
        }

        // El inventario operativo no incluye los equipos dados de baja.
        // Pasamos el token para que una API lenta no bloquee la pantalla.
        public async Task<List<EquipoInventario>> ObtenerEquiposAsync(
            CancellationToken cancelacion = default)
        {
            List<TipoEquipoInventario> tipos =
                await ObtenerTiposAsync(cancelacion);

            var equipos = await ClienteApi.Http
                .GetFromJsonAsync<List<EquipoInventario>>(
                    "api/equipos", cancelacion);

            List<EquipoInventario> lista = (equipos ?? new())
                .Where(e => e.Estado != EstadoEquipo.Baja)
                .ToList();

            foreach (EquipoInventario equipo in lista)
            {
                TipoEquipoInventario? tipo =
                    tipos.FirstOrDefault(t => t.Id == equipo.TipoEquipoId);

                equipo.TipoNombre = tipo?.Nombre ?? "Sin tipo";
            }

            return lista;
        }

        // Consultamos los datos completos de un equipo.
        public async Task<EquipoFormulario?> ObtenerEquipoAsync(int id)
        {
            return await ClienteApi.Http
                .GetFromJsonAsync<EquipoFormulario>(
                    $"api/equipos/{id}");
        }

        // Antes de eliminar, preguntamos al servidor si tiene historial.
        public async Task<PrevisualizacionEliminacionEquipo>
            PrevisualizarEliminacionAsync(int id)
        {
            using var respuesta = await ClienteApi.Http.GetAsync(
                $"api/equipos/{id}/previsualizar-eliminacion");

            await ComprobarRespuestaAsync(respuesta);

            var datos = await respuesta.Content
                .ReadFromJsonAsync<PrevisualizacionEliminacionEquipo>();

            return datos ?? throw new InvalidOperationException(
                "No se recibió información sobre el equipo.");
        }

        // Guardamos un equipo nuevo o modificamos uno existente.
        public async Task GuardarEquipoAsync(EquipoFormulario equipo)
        {
            HttpResponseMessage respuesta;

            if (equipo.Id == 0)
            {
                respuesta = await ClienteApi.Http.PostAsJsonAsync(
                    "api/equipos", equipo);
            }
            else
            {
                respuesta = await ClienteApi.Http.PutAsJsonAsync(
                    $"api/equipos/{equipo.Id}", equipo);
            }

            using (respuesta)
            {
                await ComprobarRespuestaAsync(respuesta);
            }
        }

        // El servidor decide si borra o da de baja según el historial.
        public async Task EliminarEquipoAsync(int id)
        {
            using var respuesta = await ClienteApi.Http.DeleteAsync(
                $"api/equipos/{id}/con-componentes");

            await ComprobarRespuestaAsync(respuesta);
        }

        // Mostramos en MAUI los errores que entrega la API.
        private static async Task ComprobarRespuestaAsync(
            HttpResponseMessage respuesta)
        {
            if (!respuesta.IsSuccessStatusCode)
            {
                string mensaje = await respuesta.Content
                    .ReadAsStringAsync();

                throw new InvalidOperationException(
                    $"No se pudo completar la operación: {mensaje}");
            }
        }
    }
}
