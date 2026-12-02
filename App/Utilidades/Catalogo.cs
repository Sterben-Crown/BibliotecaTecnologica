using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using BibliotecaTecnologica.Dominio.Interfaces;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Utilidades
{
    public class Catalogo<T> where T : class, IIdentificable
    {
        public ObservableCollection<T> Elementos { get; } =
            new ObservableCollection<T>();

        public void Cargar(IEnumerable<T> elementos)
        {
            ArgumentNullException.ThrowIfNull(elementos);

            List<T> copia = new List<T>(elementos);
            List<int> identificadores = new List<int>();

            // Validamos todos los datos antes de sustituir la lista.
            foreach (T elemento in copia)
            {
                if (elemento is null ||
                    elemento.Id <= 0 ||
                    identificadores.Contains(elemento.Id))
                {
                    throw new ArgumentException(
                        "El catálogo requiere elementos guardados " +
                        "con IDs únicos.");
                }

                identificadores.Add(elemento.Id);
            }

            Elementos.Clear();

            foreach (T elemento in copia)
            {
                Elementos.Add(elemento);
            }
        }

        public T? Buscar(int id)
        {
            return BuscadorEntidades.BuscarPorId<T>(
                Elementos, id);
        }

        public void Agregar(T elemento)
        {
            ArgumentNullException.ThrowIfNull(elemento);

            if (elemento.Id <= 0 ||
                Buscar(elemento.Id) is not null)
            {
                throw new ArgumentException(
                    "El elemento debe estar guardado y no repetido.");
            }

            Elementos.Add(elemento);
        }

        public void Actualizar(T elemento)
        {
            ArgumentNullException.ThrowIfNull(elemento);

            T? anterior = Buscar(elemento.Id);

            if (anterior is null)
            {
                throw new KeyNotFoundException(
                    "El elemento no está en el catálogo.");
            }

            int posicion = Elementos.IndexOf(anterior);

            Elementos[posicion] = elemento;
        }

        public bool Eliminar(int id)
        {
            T? elemento = Buscar(id);

            if (elemento is null)
            {
                return false;
            }

            return Elementos.Remove(elemento);
        }
    }
}