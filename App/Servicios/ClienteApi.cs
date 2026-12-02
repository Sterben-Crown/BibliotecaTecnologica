using System.Net;

namespace BibliotecaTecnologica.Servicios
{
    public static class ClienteApi
    {
        // Aquí se guardan las cookies de la sesión.
        private static readonly CookieContainer _cookies = new();

        private static readonly HttpClientHandler _manejador = new()
        {
            UseCookies = true,
            CookieContainer = _cookies
        };

        // Usaremos este cliente para comunicarnos con la API.
        public static HttpClient Http { get; } = new HttpClient(_manejador)
        {
            BaseAddress = new Uri("http://localhost:5166/")
        };
    }
}