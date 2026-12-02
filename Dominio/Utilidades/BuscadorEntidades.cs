using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaTecnologica.Dominio.Interfaces;

namespace BibliotecaTecnologica.Dominio.Utilidades
{
    public static class BuscadorEntidades
    {
        public static T? BuscarPorId<T>(
            IEnumerable<T> entidades,
            int id)
            where T : class, IIdentificable
        {
            ArgumentNullException.ThrowIfNull(entidades);

            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(id),
                    "El ID debe ser positivo.");
            }

            return entidades.FirstOrDefault(
                entidad => entidad.Id == id);
        }
    }
}