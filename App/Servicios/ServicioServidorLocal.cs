using System.Diagnostics;

namespace BibliotecaTecnologica.Servicios
{
    public static class ServicioServidorLocal
    {
#if WINDOWS
        private static Process? _procesoApi;

        private static readonly HttpClient _cliente = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(2)
        };

        private static async Task<bool> EstaActivoAsync()
        {
            try
            {
                using var respuesta = await _cliente.GetAsync(
                    "http://localhost:5166/api/configuracion-inicial/pendiente");

                return respuesta.IsSuccessStatusCode;
            }
            catch (HttpRequestException)
            {
                return false;
            }
            catch (TaskCanceledException)
            {
                return false;
            }
        }

        private static string? BuscarApi()
        {
            DirectoryInfo? carpeta =
                new DirectoryInfo(AppContext.BaseDirectory);

            while (carpeta != null)
            {
                string ruta = Path.Combine(
                    carpeta.FullName,
                    "Api", "bin", "Debug", "net11.0",
                    "BibliotecaTecnologica.Api.dll");

                if (File.Exists(ruta))
                {
                    return ruta;
                }

                carpeta = carpeta.Parent;
            }

            return null;
        }

        public static async Task<bool> IniciarAsync()
        {
            if (await EstaActivoAsync())
            {
                return true;
            }

            string? rutaApi = BuscarApi();

            if (rutaApi == null)
            {
                return false;
            }

            if (_procesoApi == null || _procesoApi.HasExited)
            {
                var inicio = new ProcessStartInfo
                {
                    FileName = "dotnet",
                    WorkingDirectory = Path.GetDirectoryName(rutaApi)!,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                inicio.ArgumentList.Add(rutaApi);

                inicio.Environment["ASPNETCORE_URLS"] =
                    "http://localhost:5166";

                inicio.Environment["ASPNETCORE_ENVIRONMENT"] =
                    "Development";

                _procesoApi = Process.Start(inicio);
            }

            for (int intento = 0; intento < 30; intento++)
            {
                if (await EstaActivoAsync())
                {
                    return true;
                }

                if (_procesoApi == null || _procesoApi.HasExited)
                {
                    return false;
                }

                await Task.Delay(300);
            }

            return false;
        }

        public static void Detener()
        {
            if (_procesoApi == null)
            {
                return;
            }

            try
            {
                if (!_procesoApi.HasExited)
                {
                    _procesoApi.Kill(entireProcessTree: true);
                }
            }
            catch (InvalidOperationException)
            {
            }
            finally
            {
                _procesoApi.Dispose();
                _procesoApi = null;
            }
        }
#else
        public static Task<bool> IniciarAsync()
        {
            return Task.FromResult(true);
        }

        public static void Detener()
        {
        }
#endif
    }
}