using System.Net.Http.Json;
using BibliotecaTecnologica.Modelos;

namespace BibliotecaTecnologica.Servicios
{
    public class ServicioPrestatarios
    {
        // Consultamos los alumnos registrados.
        public async Task<List<PrestatarioItem>> ListarAsync()
        {
            var lista = await ClienteApi.Http
                .GetFromJsonAsync<List<PrestatarioItem>>(
                    "api/prestatarios");

            return lista ?? new List<PrestatarioItem>();
        }

        // Registramos un alumno nuevo o modificamos uno existente.
        public async Task GuardarAsync(PrestatarioItem alumno)
        {
            var datos = new
            {
                nombre = alumno.Nombre,
                numeroControl = alumno.NumeroControl,
                activo = alumno.Activo
            };

            HttpResponseMessage respuesta;

            if (alumno.Id == 0)
            {
                respuesta = await ClienteApi.Http.PostAsJsonAsync(
                    "api/prestatarios", datos);
            }
            else
            {
                respuesta = await ClienteApi.Http.PutAsJsonAsync(
                    $"api/prestatarios/{alumno.Id}", datos);
            }

            using (respuesta)
            {
                await ComprobarRespuestaAsync(respuesta);
            }
        }

        // Eliminamos un alumno que no tenga préstamos registrados.
        public async Task EliminarAsync(int id)
        {
            using var respuesta = await ClienteApi.Http.DeleteAsync(
                $"api/prestatarios/{id}");

            await ComprobarRespuestaAsync(respuesta);
        }

        // Mostramos el error si la API rechaza una operación.
        private static async Task ComprobarRespuestaAsync(
            HttpResponseMessage respuesta)
        {
            if (!respuesta.IsSuccessStatusCode)
            {
                string mensaje = await respuesta.Content.ReadAsStringAsync();

                throw new InvalidOperationException(mensaje);
            }
        }
    }
}