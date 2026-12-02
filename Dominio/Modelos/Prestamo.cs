using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaTecnologica.Dominio.Interfaces;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public class Prestamo : IIdentificable
    {
        private readonly List<DetallePrestamo> _detalles;

        public int Id { get; }
        public int EquipoId { get; }
        public int PrestatarioId { get; }

        public int UsuarioEntregaId { get; }
        public int? UsuarioRecepcionId { get; private set; }

        public DateTimeOffset FechaPrestamo { get; }
        public DateTimeOffset FechaLimite { get; }
        public DateTimeOffset? FechaDevolucion { get; private set; }

        public string ObservacionesEntrega { get; }
        public string ObservacionesDevolucion { get; private set; }

        public bool DanadoAlDevolver { get; private set; }

        public IReadOnlyList<DetallePrestamo> Detalles =>
            _detalles.AsReadOnly();

        public EstadoPrestamo Estado => FechaDevolucion.HasValue
            ? EstadoPrestamo.Devuelto
            : EstadoPrestamo.Activo;

        public bool Vencido =>
            Estado == EstadoPrestamo.Activo &&
            DateTimeOffset.UtcNow > FechaLimite;

        public bool TieneFaltantes =>
            Estado == EstadoPrestamo.Devuelto &&
            _detalles.Any(
                detalle => detalle.CantidadDevuelta <
                           detalle.CantidadEntregada);

        // Permite reconstruir préstamos guardados, activos o devueltos.
        public Prestamo(
            int id,
            int equipoId,
            int prestatarioId,
            int usuarioEntregaId,
            DateTimeOffset fechaPrestamo,
            DateTimeOffset fechaLimite,
            IEnumerable<DetallePrestamo> detalles,
            string? observacionesEntrega = null,
            int? usuarioRecepcionId = null,
            DateTimeOffset? fechaDevolucion = null,
            string? observacionesDevolucion = null,
            bool danadoAlDevolver = false)
        {
            Id = Validacion.Entero(id, nameof(Id));

            EquipoId = Validacion.Entero(
                equipoId, nameof(EquipoId), 1);

            PrestatarioId = Validacion.Entero(
                prestatarioId, nameof(PrestatarioId), 1);

            UsuarioEntregaId = Validacion.Entero(
                usuarioEntregaId, nameof(UsuarioEntregaId), 1);

            if (fechaLimite <= fechaPrestamo)
            {
                throw new ArgumentException(
                    "La fecha límite debe ser posterior al préstamo.");
            }

            if (usuarioRecepcionId.HasValue != fechaDevolucion.HasValue)
            {
                throw new ArgumentException(
                    "La devolución requiere fecha y usuario de recepción.");
            }

            if (usuarioRecepcionId.HasValue)
            {
                Validacion.Entero(
                    usuarioRecepcionId.Value,
                    nameof(UsuarioRecepcionId),
                    1);
            }

            if (fechaDevolucion.HasValue &&
                fechaDevolucion.Value < fechaPrestamo)
            {
                throw new ArgumentException(
                    "La devolución no puede ser anterior al préstamo.");
            }

            if (!fechaDevolucion.HasValue && danadoAlDevolver)
            {
                throw new ArgumentException(
                    "El daño de devolución requiere una devolución registrada.");
            }

            ArgumentNullException.ThrowIfNull(detalles);

            _detalles = new List<DetallePrestamo>();

            foreach (DetallePrestamo detalle in detalles)
            {
                if (detalle is null)
                {
                    throw new ArgumentException(
                        "El préstamo contiene un detalle nulo.",
                        nameof(detalles));
                }

                bool componenteRepetido = _detalles.Any(
                    existente =>
                        existente.ComponenteId == detalle.ComponenteId);

                if (componenteRepetido)
                {
                    throw new ArgumentException(
                        "Los componentes del préstamo no deben repetirse.");
                }

                if (detalle.CantidadDevuelta.HasValue !=
                    fechaDevolucion.HasValue)
                {
                    throw new ArgumentException(
                        "Las cantidades devueltas no corresponden " +
                        "al estado del préstamo.");
                }

                DetallePrestamo copia = new DetallePrestamo(
                    detalle.Id,
                    detalle.ComponenteId,
                    detalle.NombreComponente,
                    detalle.Modelo,
                    detalle.CantidadEntregada,
                    detalle.CantidadDevuelta);

                _detalles.Add(copia);
            }

            FechaPrestamo = fechaPrestamo;
            FechaLimite = fechaLimite;
            FechaDevolucion = fechaDevolucion;
            UsuarioRecepcionId = usuarioRecepcionId;

            ObservacionesEntrega = Validacion.Opcional(
                observacionesEntrega,
                nameof(ObservacionesEntrega));

            ObservacionesDevolucion = Validacion.Opcional(
                observacionesDevolucion,
                nameof(ObservacionesDevolucion));

            DanadoAlDevolver = danadoAlDevolver;
        }

        // Aplica las reglas para autorizar un préstamo nuevo.
        public static Prestamo Crear(
            Equipo equipo,
            Prestatario prestatario,
            int usuarioEntregaId,
            DateTimeOffset fechaPrestamo,
            DateTimeOffset fechaLimite,
            IReadOnlyCollection<DetallePrestamo> detalles,
            string? observaciones = null)
        {
            ArgumentNullException.ThrowIfNull(equipo);
            ArgumentNullException.ThrowIfNull(prestatario);

            if (!prestatario.Activo)
            {
                throw new InvalidOperationException(
                    "El prestatario está desactivado.");
            }

            ResultadoRevision revision =
                equipo.RevisarEntrega(detalles);

            if (!revision.EsValido)
            {
                string mensaje = string.Join(
                    " ", revision.Incidencias);

                throw new InvalidOperationException(mensaje);
            }

            if (detalles.Any(detalle => detalle.Id != 0))
            {
                throw new ArgumentException(
                    "Los detalles de un préstamo nuevo deben tener ID cero.");
            }

            Prestamo prestamo = new Prestamo(
                0,
                equipo.Id,
                prestatario.Id,
                usuarioEntregaId,
                fechaPrestamo,
                fechaLimite,
                detalles,
                observaciones);

            equipo.MarcarPrestado();

            return prestamo;
        }

        // Registra las cantidades recibidas y el estado del equipo.
        public void RegistrarDevolucion(
            Equipo equipo,
            int usuarioRecepcionId,
            DateTimeOffset fechaDevolucion,
            IReadOnlyDictionary<int, int> cantidadesDevueltas,
            bool danado = false,
            string? observaciones = null)
        {
            ArgumentNullException.ThrowIfNull(equipo);
            ArgumentNullException.ThrowIfNull(cantidadesDevueltas);

            if (Estado != EstadoPrestamo.Activo)
            {
                throw new InvalidOperationException(
                    "El préstamo ya fue devuelto.");
            }

            if (equipo.Id != EquipoId ||
                equipo.Estado != EstadoEquipo.Prestado)
            {
                throw new InvalidOperationException(
                    "El equipo no coincide con el préstamo activo.");
            }

            Validacion.Entero(
                usuarioRecepcionId,
                nameof(usuarioRecepcionId),
                1);

            if (fechaDevolucion < FechaPrestamo)
            {
                throw new ArgumentException(
                    "La devolución no puede ser anterior al préstamo.");
            }

            string notas = Validacion.Opcional(
                observaciones, nameof(observaciones));

            if (cantidadesDevueltas.Count != _detalles.Count)
            {
                throw new ArgumentException(
                    "Indica la cantidad recibida para cada componente prestado.");
            }

            // Primero comprobamos todas las cantidades.
            foreach (DetallePrestamo detalle in _detalles)
            {
                bool existeCantidad = cantidadesDevueltas.TryGetValue(
                    detalle.ComponenteId,
                    out int cantidad);

                if (!existeCantidad ||
                    cantidad < 0 ||
                    cantidad > detalle.CantidadEntregada)
                {
                    throw new ArgumentException(
                        $"Cantidad devuelta inválida: {detalle.NombreComponente}.");
                }
            }

            // Después registramos la devolución.
            foreach (DetallePrestamo detalle in _detalles)
            {
                int cantidad =
                    cantidadesDevueltas[detalle.ComponenteId];

                detalle.RegistrarRecepcion(cantidad);
            }

            UsuarioRecepcionId = usuarioRecepcionId;
            FechaDevolucion = fechaDevolucion;
            ObservacionesDevolucion = notas;
            DanadoAlDevolver = danado;

            equipo.RegistrarRegreso(danado || TieneFaltantes);
        }
    }
}