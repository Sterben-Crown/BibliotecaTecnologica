namespace BibliotecaTecnologica.Dominio.Modelos
{
    public enum FamiliaEquipo
    {
        General = 0,
        Laptop = 1,
        Escritorio = 2,
        KitElectronica = 3
    }
    public enum EstadoEquipo
    {
        Disponible = 0,
        Prestado = 1,
        Mantenimiento = 2,
        Baja = 3
    }
    public enum TipoAlmacenamiento
    {
        Hdd = 0,
        Ssd = 1,
        Mixto = 2
    }
    public enum EstadoPrestamo
    {
        Activo = 0,
        Devuelto = 1
    }
}