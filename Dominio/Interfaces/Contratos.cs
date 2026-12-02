using System.Collections.Generic;
using BibliotecaTecnologica.Dominio.Modelos;


namespace BibliotecaTecnologica.Dominio.Interfaces
{
    public interface IIdentificable
    {
        int Id { get; }
    }

    public interface IRevisable
    {
        ResultadoRevision RevisarEntrega(
            IReadOnlyCollection<DetallePrestamo> detalles);
    }
}