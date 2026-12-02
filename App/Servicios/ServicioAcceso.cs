using System.Net;
using System.Net.Http.Json;

namespace BibliotecaTecnologica.Servicios
{
    public class ServicioAcceso
    {
        // Enviamos los datos del inicio de sesión.
        public async Task<RespuestaAcceso> IngresarAsync(
            string usuario, string contrasena)
        {
            var datos = new
            {
                nombreUsuario = usuario.Trim(),
                contrasena = contrasena
            };

            using var respuesta = await ClienteApi.Http.PostAsJsonAsync(
                "api/acceso/ingresar", datos);

            if (respuesta.StatusCode == HttpStatusCode.Unauthorized)
            {
                throw new UnauthorizedAccessException(
                    "Usuario o contraseña incorrectos.");
            }

            if (!respuesta.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    "No se pudo iniciar sesión.");
            }

            var cuenta = await respuesta.Content
                .ReadFromJsonAsync<RespuestaAcceso>();

            return cuenta ?? throw new InvalidOperationException(
                "No se recibieron los datos de la cuenta.");
        }

        // Comprobamos que la API reconozca nuestra sesión.
        public async Task<bool> SesionActivaAsync()
        {
            using var respuesta = await ClienteApi.Http.GetAsync(
                "api/acceso/sesion");

            return respuesta.IsSuccessStatusCode;
        }
    }

    // Estos son los datos que la API devuelve al ingresar.
    public class RespuestaAcceso
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }
}