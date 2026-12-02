
using System.Net.Http.Json;
using BibliotecaTecnologica.Modelos;

namespace BibliotecaTecnologica.Servicios
{
    public class ServicioUsuarios
    {
        // Consultamos si el usuario actual puede administrar cuentas.
        public async Task<bool> EsAdministradorAsync()
        {
            using var respuesta = await ClienteApi.Http.GetAsync(
                "api/usuarios");

            return respuesta.IsSuccessStatusCode;
        }

        // Consultamos las cuentas registradas en SQL Server.
        public async Task<List<UsuarioItem>> ListarAsync()
        {
            var usuarios = await ClienteApi.Http
                .GetFromJsonAsync<List<UsuarioItem>>("api/usuarios");

            return usuarios ?? new List<UsuarioItem>();
        }

        // Creamos una cuenta nueva o modificamos una existente.
        public async Task GuardarAsync(
            UsuarioItem usuario,
            string contrasena)
        {
            HttpResponseMessage respuesta;

            if (usuario.Id == 0)
            {
                // Creamos un usuario nuevo.
                var datos = new
                {
                    nombre = usuario.Nombre,
                    nombreUsuario = usuario.NombreUsuario,
                    contrasena = contrasena,
                    rol = usuario.Rol
                };

                respuesta = await ClienteApi.Http.PostAsJsonAsync(
                    "api/usuarios", datos);
            }
            else
            {
                // Modificamos una cuenta que ya existe.
                var datos = new
                {
                    nombre = usuario.Nombre,
                    nombreUsuario = usuario.NombreUsuario,
                    contrasena = string.IsNullOrEmpty(contrasena)
                        ? null : contrasena,
                    rol = usuario.Rol,
                    activo = usuario.Activo
                };

                respuesta = await ClienteApi.Http.PutAsJsonAsync(
                    $"api/usuarios/{usuario.Id}", datos);
            }

            using (respuesta)
            {
                if (!respuesta.IsSuccessStatusCode)
                {
                    string mensaje =
                        await respuesta.Content.ReadAsStringAsync();

                    throw new InvalidOperationException(mensaje);
                }
            }
        }
    }
}
