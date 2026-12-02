using System.Net.Http.Json;

namespace BibliotecaTecnologica.Servicios
{
    public class ServicioConfiguracionInicial
    {
        private static readonly HttpClient _cliente = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5166/")
        };

        // Revisamos si todavía falta crear el administrador.
        public async Task<bool> EstaPendienteAsync()
        {
            var resultado = await _cliente.GetFromJsonAsync<EstadoInicial>(
                "api/configuracion-inicial/pendiente");

            return resultado?.Pendiente ?? false;
        }

        // Enviamos los datos para crear el primer administrador.
        public async Task<string?> CrearAdministradorAsync(
            string nombre,
            string usuario,
            string contrasena,
            string confirmar)
        {
            var datos = new
            {
                nombre = nombre,
                nombreUsuario = usuario,
                contrasena = contrasena,
                confirmarContrasena = confirmar
            };

            var respuesta = await _cliente.PostAsJsonAsync(
                "api/configuracion-inicial/crear-administrador",
                datos);

            if (respuesta.IsSuccessStatusCode)
            {
                return null;
            }

            return await respuesta.Content.ReadAsStringAsync();
        }

        // Representa el resultado que nos devuelve la API.
        private class EstadoInicial
        {
            public bool Pendiente { get; set; }
        }
    }
}