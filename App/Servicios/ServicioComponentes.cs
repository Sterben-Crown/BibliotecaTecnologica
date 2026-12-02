using System.Net.Http.Json;
using BibliotecaTecnologica.Modelos;

namespace BibliotecaTecnologica.Servicios
{
    // Todos los cambios se guardan realmente en SQL Server mediante la API.
    public class ServicioComponentes
    {
        public async Task<List<ComponenteEquipoItem>> ListarAsync(int equipoId)
        {
            using var respuesta = await ClienteApi.Http.GetAsync(
                $"api/componentes?equipoId={equipoId}");

            await VerificarRespuestaAsync(respuesta);

            var lista = await respuesta.Content
                .ReadFromJsonAsync<List<ComponenteEquipoItem>>();

            return lista ?? new List<ComponenteEquipoItem>();
        }

        public async Task GuardarAsync(ComponenteEquipoItem componente)
        {
            // Enviamos solo los campos que recibe ComponenteSolicitud.
            var solicitud = new
            {
                equipoId = componente.EquipoId,
                nombre = componente.Nombre,
                modelo = componente.Modelo,
                cantidadEsperada = componente.CantidadEsperada,
                obligatorio = componente.Obligatorio
            };

            using var respuesta = componente.Id == 0
                ? await ClienteApi.Http.PostAsJsonAsync(
                    "api/componentes", solicitud)
                : await ClienteApi.Http.PutAsJsonAsync(
                    $"api/componentes/{componente.Id}", solicitud);

            await VerificarRespuestaAsync(respuesta);
        }

        public async Task EliminarAsync(int componenteId)
        {
            using var respuesta = await ClienteApi.Http.DeleteAsync(
                $"api/componentes/{componenteId}");

            await VerificarRespuestaAsync(respuesta);
        }

        private static async Task VerificarRespuestaAsync(
            HttpResponseMessage respuesta)
        {
            if (respuesta.IsSuccessStatusCode)
                return;

            string error = await respuesta.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"La API rechazó la operación ({(int)respuesta.StatusCode}): " +
                error);
        }
    }
}
