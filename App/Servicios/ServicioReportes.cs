using System.Net.Http.Json;
using BibliotecaTecnologica.Modelos;

namespace BibliotecaTecnologica.Servicios
{
    public class ServicioReportes
    {
        // Consultamos el reporte de inventario.
        public async Task<List<ReporteInventarioItem>>
            ObtenerInventarioAsync()
        {
            var datos = await ClienteApi.Http
                .GetFromJsonAsync<List<ReporteInventarioItem>>(
                    "api/reportes/inventario");

            return datos ?? new List<ReporteInventarioItem>();
        }

        // Consultamos el historial de préstamos.
        public async Task<List<ReportePrestamoItem>>
            ObtenerPrestamosAsync()
        {
            var datos = await ClienteApi.Http
                .GetFromJsonAsync<List<ReportePrestamoItem>>(
                    "api/reportes/prestamos");

            return datos ?? new List<ReportePrestamoItem>();
        }
    }
}