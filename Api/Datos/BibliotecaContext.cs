using BibliotecaTecnologica.Api.Modelos;
using BibliotecaTecnologica.Dominio.Modelos;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaTecnologica.Api.Datos
{
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
            : base(options)
        {
        }

        public DbSet<TipoEquipoRegistro> TiposEquipo => Set<TipoEquipoRegistro>();
        public DbSet<EquipoRegistro> Equipos => Set<EquipoRegistro>();
        public DbSet<ComponenteRegistro> ComponentesEquipo => Set<ComponenteRegistro>();
        public DbSet<PrestatarioRegistro> Prestatarios => Set<PrestatarioRegistro>();
        public DbSet<UsuarioSistemaRegistro> UsuariosSistema => Set<UsuarioSistemaRegistro>();
        public DbSet<PrestamoRegistro> Prestamos => Set<PrestamoRegistro>();
        public DbSet<DetallePrestamoRegistro> DetallesPrestamo => Set<DetallePrestamoRegistro>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.HasDefaultSchema("dbo");

            modelBuilder.Entity<TipoEquipoRegistro>(entidad =>
            {
                entidad.ToTable("TiposEquipo", tabla =>
                {
                    tabla.HasCheckConstraint(
                        "CK_TiposEquipo_Familia",
                        "[Familia] IN (0, 1, 2, 3)");

                    tabla.HasCheckConstraint(
                        "CK_TiposEquipo_Nombre",
                        "LEN(LTRIM(RTRIM([Nombre]))) > 0");
                });

                entidad.HasKey(e => e.Id);

                entidad.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(e => e.Descripcion)
                    .HasMaxLength(500)
                    .IsRequired();

                entidad.Property(e => e.Familia)
                    .HasConversion<int>();

                entidad.HasIndex(e => e.Nombre)
                    .IsUnique();

                entidad.HasData(
                    new TipoEquipoRegistro
                    {
                        Id = 1,
                        Nombre = "Laptop",
                        Familia = FamiliaEquipo.Laptop
                    },
                    new TipoEquipoRegistro
                    {
                        Id = 2,
                        Nombre = "Computadora de escritorio",
                        Familia = FamiliaEquipo.Escritorio
                    },
                    new TipoEquipoRegistro
                    {
                        Id = 3,
                        Nombre = "Kit de electrónica",
                        Familia = FamiliaEquipo.KitElectronica
                    },
                    new TipoEquipoRegistro
                    {
                        Id = 4,
                        Nombre = "Proyector",
                        Familia = FamiliaEquipo.General
                    }
                );
            });

            modelBuilder.Entity<EquipoRegistro>(entidad =>
            {
                entidad.ToTable("Equipos", tabla =>
                {
                    tabla.HasCheckConstraint(
                        "CK_Equipos_Nombre",
                        "LEN(LTRIM(RTRIM([Nombre]))) > 0");

                    tabla.HasCheckConstraint(
                        "CK_Equipos_Estado",
                        "[Estado] IN (0, 1, 2, 3)");

                    tabla.HasCheckConstraint(
                        "CK_Equipos_Ram",
                        "[RamGB] IS NULL OR [RamGB] > 0");

                    tabla.HasCheckConstraint(
                        "CK_Equipos_Capacidad",
                        "[AlmacenamientoGB] IS NULL OR [AlmacenamientoGB] > 0");

                    tabla.HasCheckConstraint(
                        "CK_Equipos_Almacenamiento",
                        "[Almacenamiento] IS NULL OR [Almacenamiento] IN (0, 1, 2)");
                });

                entidad.HasKey(e => e.Id);

                entidad.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(e => e.NumeroSerie)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(e => e.ModeloPlaca)
                    .HasMaxLength(100);

                entidad.Property(e => e.Observaciones)
                    .HasMaxLength(500)
                    .IsRequired();

                entidad.Property(e => e.Estado)
                    .HasConversion<int>();

                entidad.Property(e => e.Almacenamiento)
                    .HasConversion<int>();

                entidad.HasIndex(e => e.NumeroSerie)
                    .IsUnique()
                    .HasFilter("[NumeroSerie] <> N''");

                entidad.HasOne<TipoEquipoRegistro>()
                    .WithMany()
                    .HasForeignKey(e => e.TipoEquipoId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<ComponenteRegistro>(entidad =>
            {
                entidad.ToTable("ComponentesEquipo", tabla =>
                {
                    tabla.HasCheckConstraint(
                        "CK_Componentes_Nombre",
                        "LEN(LTRIM(RTRIM([Nombre]))) > 0");

                    tabla.HasCheckConstraint(
                        "CK_Componentes_Cantidad",
                        "[CantidadEsperada] > 0");
                });

                entidad.HasKey(e => e.Id);

                entidad.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(e => e.Modelo)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.HasOne<EquipoRegistro>()
                    .WithMany()
                    .HasForeignKey(e => e.EquipoId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<PrestatarioRegistro>(entidad =>
            {
                entidad.ToTable("Prestatarios", tabla =>
                {
                    tabla.HasCheckConstraint(
                        "CK_Prestatarios_Nombre",
                        "LEN(LTRIM(RTRIM([Nombre]))) > 0");

                    tabla.HasCheckConstraint(
                        "CK_Prestatarios_Control",
                        "LEN(LTRIM(RTRIM([NumeroControl]))) > 0");
                });

                entidad.HasKey(e => e.Id);

                entidad.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(e => e.NumeroControl)
                    .HasMaxLength(30)
                    .IsRequired();

                entidad.HasIndex(e => e.NumeroControl)
                    .IsUnique();
            });

            modelBuilder.Entity<UsuarioSistemaRegistro>(entidad =>
            {
                entidad.ToTable("UsuariosSistema", tabla =>
                {
                    tabla.HasCheckConstraint(
                        "CK_Usuarios_Nombre",
                        "LEN(LTRIM(RTRIM([Nombre]))) > 0");

                    tabla.HasCheckConstraint(
                        "CK_Usuarios_Cuenta",
                        "LEN(LTRIM(RTRIM([NombreUsuario]))) > 0");

                    tabla.HasCheckConstraint(
                        "CK_Usuarios_Hash",
                        "LEN([PasswordHash]) > 0");

                    tabla.HasCheckConstraint(
                        "CK_Usuarios_Rol",
                        "[Rol] IN (N'Administrador', N'Operador')");
                });

                entidad.HasKey(e => e.Id);

                entidad.Property(e => e.Nombre)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(e => e.NombreUsuario)
                    .HasMaxLength(50)
                    .IsRequired();

                entidad.Property(e => e.PasswordHash)
                    .HasMaxLength(512)
                    .IsRequired();

                entidad.Property(e => e.Rol)
                    .HasMaxLength(20)
                    .IsRequired();

                entidad.HasIndex(e => e.NombreUsuario)
                    .IsUnique();
            });

            modelBuilder.Entity<PrestamoRegistro>(entidad =>
            {
                entidad.ToTable("Prestamos", tabla =>
                {
                    tabla.HasCheckConstraint(
                        "CK_Prestamos_Fechas",
                        "[FechaLimite] > [FechaPrestamo] AND ([FechaDevolucion] IS NULL OR [FechaDevolucion] >= [FechaPrestamo])");

                    tabla.HasCheckConstraint(
                        "CK_Prestamos_Recepcion",
                        "([FechaDevolucion] IS NULL AND [UsuarioRecepcionId] IS NULL) OR ([FechaDevolucion] IS NOT NULL AND [UsuarioRecepcionId] IS NOT NULL)");

                    tabla.HasCheckConstraint(
                        "CK_Prestamos_Dano",
                        "[DanadoAlDevolver] = 0 OR [FechaDevolucion] IS NOT NULL");
                });

                entidad.HasKey(e => e.Id);

                entidad.Property(e => e.FechaPrestamo)
                    .HasColumnType("datetimeoffset");

                entidad.Property(e => e.FechaLimite)
                    .HasColumnType("datetimeoffset");

                entidad.Property(e => e.FechaDevolucion)
                    .HasColumnType("datetimeoffset");

                entidad.Property(e => e.ObservacionesEntrega)
                    .HasMaxLength(500)
                    .IsRequired();

                entidad.Property(e => e.ObservacionesDevolucion)
                    .HasMaxLength(500)
                    .IsRequired();

                entidad.HasIndex(e => e.EquipoId)
                    .IsUnique()
                    .HasFilter("[FechaDevolucion] IS NULL");

                entidad.HasOne<EquipoRegistro>()
                    .WithMany()
                    .HasForeignKey(e => e.EquipoId)
                    .OnDelete(DeleteBehavior.NoAction);

                entidad.HasOne<PrestatarioRegistro>()
                    .WithMany()
                    .HasForeignKey(e => e.PrestatarioId)
                    .OnDelete(DeleteBehavior.NoAction);

                entidad.HasOne<UsuarioSistemaRegistro>()
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioEntregaId)
                    .OnDelete(DeleteBehavior.NoAction);

                entidad.HasOne<UsuarioSistemaRegistro>()
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioRecepcionId)
                    .OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<DetallePrestamoRegistro>(entidad =>
            {
                entidad.ToTable("DetallesPrestamo", tabla =>
                {
                    tabla.HasCheckConstraint(
                        "CK_Detalles_Nombre",
                        "LEN(LTRIM(RTRIM([NombreComponente]))) > 0");

                    tabla.HasCheckConstraint(
                        "CK_Detalles_Entrega",
                        "[CantidadEntregada] >= 0");

                    tabla.HasCheckConstraint(
                        "CK_Detalles_Devolucion",
                        "[CantidadDevuelta] IS NULL OR ([CantidadDevuelta] >= 0 AND [CantidadDevuelta] <= [CantidadEntregada])");
                });

                entidad.HasKey(e => e.Id);

                entidad.Property(e => e.NombreComponente)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.Property(e => e.Modelo)
                    .HasMaxLength(100)
                    .IsRequired();

                entidad.HasIndex(e => new
                {
                    e.PrestamoId,
                    e.ComponenteId
                })
                    .IsUnique();

                entidad.HasOne<PrestamoRegistro>()
                    .WithMany()
                    .HasForeignKey(e => e.PrestamoId)
                    .OnDelete(DeleteBehavior.NoAction);

                entidad.HasOne<ComponenteRegistro>()
                    .WithMany()
                    .HasForeignKey(e => e.ComponenteId)
                    .OnDelete(DeleteBehavior.NoAction);
            });
        }
    }
}