using System;

namespace BibliotecaTecnologica.Dominio.Utilidades
{
    internal static class Validacion
    {
        public static string Texto(
            string? valor, string campo, int maximo = 100)
        {
            if (maximo <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximo),
                    "La longitud máxima debe ser mayor que cero.");
            }

            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ArgumentException(
                    $"El campo {campo} es obligatorio.", campo);
            }

            string texto = valor.Trim();

            if (texto.Length > maximo)
            {
                throw new ArgumentException(
                    $"El campo {campo} no puede superar {maximo} caracteres.",
                    campo);
            }

            return texto;
        }

        public static string Opcional(
            string? valor, string campo, int maximo = 500)
        {
            if (maximo <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximo),
                    "La longitud máxima debe ser mayor que cero.");
            }

            string texto = valor?.Trim() ?? string.Empty;

            if (texto.Length > maximo)
            {
                throw new ArgumentException(
                    $"El campo {campo} no puede superar {maximo} caracteres.",
                    campo);
            }

            return texto;
        }

        public static int Entero(
            int valor, string campo, int minimo = 0)
        {
            if (valor < minimo)
            {
                throw new ArgumentOutOfRangeException(
                    campo,
                    valor,
                    $"El campo {campo} debe ser mayor o igual que {minimo}.");
            }

            return valor;
        }
    }
}