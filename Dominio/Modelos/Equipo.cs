using System;
using System.Collections.Generic;
using System.Linq;
using BibliotecaTecnologica.Dominio.Interfaces;
using BibliotecaTecnologica.Dominio.Utilidades;

namespace BibliotecaTecnologica.Dominio.Modelos
{
    public abstract class Equipo : IIdentificable, IRevisable
    {
        private string _nombre = string.Empty;
        private string _numeroSerie = string.Empty;
        private readonly List<Componente> _componentes = new();

        public int Id { get; }
        public TipoEquipo Tipo { get; }
        public int TipoEquipoId => Tipo.Id;

        public EstadoEquipo Estado { get; private set; }

        public IReadOnlyList<Componente> Componentes =>
            _componentes.AsReadOnly();

        public string Nombre
        {
            get => _nombre;
            set => _nombre = Validacion.Texto(
                value, nameof(Nombre));
        }

        public string NumeroSerie
        {
            get => _numeroSerie;
            set => _numeroSerie = Validacion.Opcional(
                value, nameof(NumeroSerie), 100);
        }

        protected Equipo(
            int id,
            string nombre,
            string? numeroSerie,
            TipoEquipo tipo,
            FamiliaEquipo familiaEsperada,
            EstadoEquipo estado,
            IEnumerable<Componente>? componentes)
        {
            Id = Validacion.Entero(id, nameof(Id));

            Tipo = tipo ??
                throw new ArgumentNullException(nameof(tipo));

            if (tipo.Familia != familiaEsperada)
            {
                throw new ArgumentException(
                    "El tipo no corresponde a esta clase de equipo.");
            }

            if (!Enum.IsDefined(estado))
            {
                throw new ArgumentException(
                    "El estado del equipo no es válido.");
            }

            Nombre = nombre;
            NumeroSerie = numeroSerie ?? string.Empty;
            Estado = estado;

            foreach (Componente componente in
                componentes ?? Array.Empty<Componente>())
            {
                ValidarComponente(componente);
                _componentes.Add(componente);
            }
        }

        public void AgregarComponente(Componente componente)
        {
            ComprobarEdicion();
            ValidarComponente(componente);
            _componentes.Add(componente);
        }

        public void QuitarComponente(Componente componente)
        {
            ComprobarEdicion();

            if (!_componentes.Remove(componente))
            {
                throw new InvalidOperationException(
                    "El componente no pertenece al equipo.");
            }
        }

        private void ComprobarEdicion()
        {
            if (Estado == EstadoEquipo.Prestado ||
                Estado == EstadoEquipo.Baja)
            {
                throw new InvalidOperationException(
                    "El estado impide modificar componentes.");
            }
        }

        private void ValidarComponente(Componente componente)
        {
            ArgumentNullException.ThrowIfNull(componente);

            if (componente.EquipoId != Id)
            {
                throw new ArgumentException(
                    "El componente pertenece a otro equipo.");
            }

            if (componente.Id > 0 &&
                _componentes.Any(c => c.Id == componente.Id))
            {
                throw new ArgumentException(
                    "El componente ya está agregado.");
            }
        }

        public abstract string ObtenerFichaTecnica();

        public virtual ResultadoRevision RevisarEntrega(
            IReadOnlyCollection<DetallePrestamo> detalles)
        {
            ArgumentNullException.ThrowIfNull(detalles);

            if (detalles.Any(d => d is null))
            {
                throw new ArgumentException(
                    "La entrega contiene un detalle nulo.",
                    nameof(detalles));
            }

            var incidencias = new List<string>();

            if (Id == 0 || Tipo.Id == 0)
            {
                incidencias.Add(
                    "Guarda el equipo y su tipo antes de prestarlo.");
            }

            if (Estado != EstadoEquipo.Disponible)
            {
                incidencias.Add(
                    "El equipo no está disponible.");
            }

            if (!Tipo.Activo)
            {
                incidencias.Add(
                    "El tipo de equipo está desactivado.");
            }

            if (detalles.Select(d => d.ComponenteId)
                .Distinct().Count() != detalles.Count)
            {
                incidencias.Add(
                    "Hay componentes repetidos en la entrega.");
            }

            foreach (DetallePrestamo detalle in detalles)
            {
                Componente? componente = _componentes.Find(
                    c => c.Id == detalle.ComponenteId);

                if (componente is null)
                {
                    incidencias.Add(
                        $"{detalle.NombreComponente} no pertenece al equipo.");

                    continue;
                }

                if (detalle.CantidadEntregada >
                    componente.CantidadEsperada)
                {
                    incidencias.Add(
                        $"La cantidad de {componente.Nombre} supera la disponible.");
                }

                if (detalle.NombreComponente != componente.Nombre ||
                    detalle.Modelo != componente.Modelo)
                {
                    incidencias.Add(
                        $"Los datos de {componente.Nombre} no coinciden con el catálogo.");
                }

                if (detalle.CantidadDevuelta.HasValue)
                {
                    incidencias.Add(
                        "Una entrega nueva no debe incluir cantidades devueltas.");
                }
            }

            foreach (Componente componente in _componentes)
            {
                if (componente.Id == 0)
                {
                    incidencias.Add(
                        $"Guarda el componente {componente.Nombre} antes de prestarlo.");
                }

                DetallePrestamo? detalle = detalles.FirstOrDefault(
                    d => d.ComponenteId == componente.Id);

                if (componente.Obligatorio &&
                    (detalle is null ||
                     detalle.CantidadEntregada != componente.CantidadEsperada))
                {
                    incidencias.Add(
                        $"Entrega completa requerida: {componente.Nombre}.");
                }
            }

            return new ResultadoRevision(Id, incidencias);
        }

        internal void MarcarPrestado()
        {
            if (Estado != EstadoEquipo.Disponible)
            {
                throw new InvalidOperationException(
                    "El equipo no está disponible.");
            }

            Estado = EstadoEquipo.Prestado;
        }

        internal void RegistrarRegreso(bool requiereMantenimiento)
        {
            if (Estado != EstadoEquipo.Prestado)
            {
                throw new InvalidOperationException(
                    "El equipo no está registrado como prestado.");
            }

            Estado = requiereMantenimiento
                ? EstadoEquipo.Mantenimiento
                : EstadoEquipo.Disponible;
        }

        public void EnviarAMantenimiento()
        {
            if (Estado != EstadoEquipo.Disponible)
            {
                throw new InvalidOperationException(
                    "Solo un equipo disponible puede enviarse a mantenimiento.");
            }

            Estado = EstadoEquipo.Mantenimiento;
        }

        public void CompletarMantenimiento()
        {
            if (Estado != EstadoEquipo.Mantenimiento)
            {
                throw new InvalidOperationException(
                    "El equipo no está en mantenimiento.");
            }

            Estado = EstadoEquipo.Disponible;
        }

        public void DarDeBaja()
        {
            if (Estado == EstadoEquipo.Prestado)
            {
                throw new InvalidOperationException(
                    "Primero registra la devolución.");
            }

            Estado = EstadoEquipo.Baja;
        }
    }
}