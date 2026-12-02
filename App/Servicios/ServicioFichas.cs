
using System.Net.Http.Json;
using BibliotecaTecnologica.Modelos;

namespace BibliotecaTecnologica.Servicios
{
    public class ServicioFichas
    {
        // Buscamos la ficha de un equipo por su ID.
        public async Task<FichaEquipoItem?> ObtenerFichaAsync(int id)
        {
            // La API genera las fichas usando las clases del Dominio.
            using var respuesta = await ClienteApi.Http.GetAsync(
                "api/fichas");

            if (!respuesta.IsSuccessStatusCode)
            {
                string error = await respuesta.Content.ReadAsStringAsync();

                throw new InvalidOperationException(
                    "No se pudieron consultar las fichas: " + error);
            }

            var fichas = await respuesta.Content
                .ReadFromJsonAsync<List<FichaEquipoItem>>();

            // Encontramos el equipo que seleccionó el usuario.
            return fichas?.FirstOrDefault(f => f.Id == id);
        }
    }
}
