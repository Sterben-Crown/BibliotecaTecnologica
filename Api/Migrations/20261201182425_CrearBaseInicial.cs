using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BibliotecaTecnologica.Api.Migrations;

/// <inheritdoc />
public partial class _20261201182425_CrearBaseInicial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "dbo");

        migrationBuilder.CreateTable(
            name: "Prestatarios",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                NumeroControl = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Activo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Prestatarios", x => x.Id);
                table.CheckConstraint("CK_Prestatarios_Control", "LEN(LTRIM(RTRIM([NumeroControl]))) > 0");
                table.CheckConstraint("CK_Prestatarios_Nombre", "LEN(LTRIM(RTRIM([Nombre]))) > 0");
            });

        migrationBuilder.CreateTable(
            name: "TiposEquipo",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Familia = table.Column<int>(type: "int", nullable: false),
                Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                Activo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TiposEquipo", x => x.Id);
                table.CheckConstraint("CK_TiposEquipo_Familia", "[Familia] IN (0, 1, 2, 3)");
                table.CheckConstraint("CK_TiposEquipo_Nombre", "LEN(LTRIM(RTRIM([Nombre]))) > 0");
            });

        migrationBuilder.CreateTable(
            name: "UsuariosSistema",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                NombreUsuario = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(512)", maxLength: 512, nullable: false),
                Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Activo = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UsuariosSistema", x => x.Id);
                table.CheckConstraint("CK_Usuarios_Cuenta", "LEN(LTRIM(RTRIM([NombreUsuario]))) > 0");
                table.CheckConstraint("CK_Usuarios_Hash", "LEN([PasswordHash]) > 0");
                table.CheckConstraint("CK_Usuarios_Nombre", "LEN(LTRIM(RTRIM([Nombre]))) > 0");
                table.CheckConstraint("CK_Usuarios_Rol", "[Rol] IN (N'Administrador', N'Operador')");
            });

        migrationBuilder.CreateTable(
            name: "Equipos",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TipoEquipoId = table.Column<int>(type: "int", nullable: false),
                Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                NumeroSerie = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Estado = table.Column<int>(type: "int", nullable: false),
                RamGB = table.Column<int>(type: "int", nullable: true),
                AlmacenamientoGB = table.Column<int>(type: "int", nullable: true),
                Almacenamiento = table.Column<int>(type: "int", nullable: true),
                BateriaFunciona = table.Column<bool>(type: "bit", nullable: true),
                IncluyePerifericos = table.Column<bool>(type: "bit", nullable: true),
                ModeloPlaca = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Equipos", x => x.Id);
                table.CheckConstraint("CK_Equipos_Almacenamiento", "[Almacenamiento] IS NULL OR [Almacenamiento] IN (0, 1, 2)");
                table.CheckConstraint("CK_Equipos_Capacidad", "[AlmacenamientoGB] IS NULL OR [AlmacenamientoGB] > 0");
                table.CheckConstraint("CK_Equipos_Estado", "[Estado] IN (0, 1, 2, 3)");
                table.CheckConstraint("CK_Equipos_Nombre", "LEN(LTRIM(RTRIM([Nombre]))) > 0");
                table.CheckConstraint("CK_Equipos_Ram", "[RamGB] IS NULL OR [RamGB] > 0");
                table.ForeignKey(
                    name: "FK_Equipos_TiposEquipo_TipoEquipoId",
                    column: x => x.TipoEquipoId,
                    principalSchema: "dbo",
                    principalTable: "TiposEquipo",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "ComponentesEquipo",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EquipoId = table.Column<int>(type: "int", nullable: false),
                Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Modelo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CantidadEsperada = table.Column<int>(type: "int", nullable: false),
                Obligatorio = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ComponentesEquipo", x => x.Id);
                table.CheckConstraint("CK_Componentes_Cantidad", "[CantidadEsperada] > 0");
                table.CheckConstraint("CK_Componentes_Nombre", "LEN(LTRIM(RTRIM([Nombre]))) > 0");
                table.ForeignKey(
                    name: "FK_ComponentesEquipo_Equipos_EquipoId",
                    column: x => x.EquipoId,
                    principalSchema: "dbo",
                    principalTable: "Equipos",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "Prestamos",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                EquipoId = table.Column<int>(type: "int", nullable: false),
                PrestatarioId = table.Column<int>(type: "int", nullable: false),
                UsuarioEntregaId = table.Column<int>(type: "int", nullable: false),
                UsuarioRecepcionId = table.Column<int>(type: "int", nullable: true),
                FechaPrestamo = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                FechaLimite = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                FechaDevolucion = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                ObservacionesEntrega = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                ObservacionesDevolucion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                DanadoAlDevolver = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Prestamos", x => x.Id);
                table.CheckConstraint("CK_Prestamos_Dano", "[DanadoAlDevolver] = 0 OR [FechaDevolucion] IS NOT NULL");
                table.CheckConstraint("CK_Prestamos_Fechas", "[FechaLimite] > [FechaPrestamo] AND ([FechaDevolucion] IS NULL OR [FechaDevolucion] >= [FechaPrestamo])");
                table.CheckConstraint("CK_Prestamos_Recepcion", "([FechaDevolucion] IS NULL AND [UsuarioRecepcionId] IS NULL) OR ([FechaDevolucion] IS NOT NULL AND [UsuarioRecepcionId] IS NOT NULL)");
                table.ForeignKey(
                    name: "FK_Prestamos_Equipos_EquipoId",
                    column: x => x.EquipoId,
                    principalSchema: "dbo",
                    principalTable: "Equipos",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Prestamos_Prestatarios_PrestatarioId",
                    column: x => x.PrestatarioId,
                    principalSchema: "dbo",
                    principalTable: "Prestatarios",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Prestamos_UsuariosSistema_UsuarioEntregaId",
                    column: x => x.UsuarioEntregaId,
                    principalSchema: "dbo",
                    principalTable: "UsuariosSistema",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_Prestamos_UsuariosSistema_UsuarioRecepcionId",
                    column: x => x.UsuarioRecepcionId,
                    principalSchema: "dbo",
                    principalTable: "UsuariosSistema",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "DetallesPrestamo",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PrestamoId = table.Column<int>(type: "int", nullable: false),
                ComponenteId = table.Column<int>(type: "int", nullable: false),
                NombreComponente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Modelo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                CantidadEntregada = table.Column<int>(type: "int", nullable: false),
                CantidadDevuelta = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_DetallesPrestamo", x => x.Id);
                table.CheckConstraint("CK_Detalles_Devolucion", "[CantidadDevuelta] IS NULL OR ([CantidadDevuelta] >= 0 AND [CantidadDevuelta] <= [CantidadEntregada])");
                table.CheckConstraint("CK_Detalles_Entrega", "[CantidadEntregada] >= 0");
                table.CheckConstraint("CK_Detalles_Nombre", "LEN(LTRIM(RTRIM([NombreComponente]))) > 0");
                table.ForeignKey(
                    name: "FK_DetallesPrestamo_ComponentesEquipo_ComponenteId",
                    column: x => x.ComponenteId,
                    principalSchema: "dbo",
                    principalTable: "ComponentesEquipo",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_DetallesPrestamo_Prestamos_PrestamoId",
                    column: x => x.PrestamoId,
                    principalSchema: "dbo",
                    principalTable: "Prestamos",
                    principalColumn: "Id");
            });

        migrationBuilder.InsertData(
            schema: "dbo",
            table: "TiposEquipo",
            columns: new[] { "Id", "Activo", "Descripcion", "Familia", "Nombre" },
            values: new object[,]
            {
                { 1, true, "", 1, "Laptop" },
                { 2, true, "", 2, "Computadora de escritorio" },
                { 3, true, "", 3, "Kit de electrónica" },
                { 4, true, "", 0, "Proyector" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_ComponentesEquipo_EquipoId",
            schema: "dbo",
            table: "ComponentesEquipo",
            column: "EquipoId");

        migrationBuilder.CreateIndex(
            name: "IX_DetallesPrestamo_ComponenteId",
            schema: "dbo",
            table: "DetallesPrestamo",
            column: "ComponenteId");

        migrationBuilder.CreateIndex(
            name: "IX_DetallesPrestamo_PrestamoId_ComponenteId",
            schema: "dbo",
            table: "DetallesPrestamo",
            columns: new[] { "PrestamoId", "ComponenteId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Equipos_NumeroSerie",
            schema: "dbo",
            table: "Equipos",
            column: "NumeroSerie",
            unique: true,
            filter: "[NumeroSerie] <> N''");

        migrationBuilder.CreateIndex(
            name: "IX_Equipos_TipoEquipoId",
            schema: "dbo",
            table: "Equipos",
            column: "TipoEquipoId");

        migrationBuilder.CreateIndex(
            name: "IX_Prestamos_EquipoId",
            schema: "dbo",
            table: "Prestamos",
            column: "EquipoId",
            unique: true,
            filter: "[FechaDevolucion] IS NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Prestamos_PrestatarioId",
            schema: "dbo",
            table: "Prestamos",
            column: "PrestatarioId");

        migrationBuilder.CreateIndex(
            name: "IX_Prestamos_UsuarioEntregaId",
            schema: "dbo",
            table: "Prestamos",
            column: "UsuarioEntregaId");

        migrationBuilder.CreateIndex(
            name: "IX_Prestamos_UsuarioRecepcionId",
            schema: "dbo",
            table: "Prestamos",
            column: "UsuarioRecepcionId");

        migrationBuilder.CreateIndex(
            name: "IX_Prestatarios_NumeroControl",
            schema: "dbo",
            table: "Prestatarios",
            column: "NumeroControl",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TiposEquipo_Nombre",
            schema: "dbo",
            table: "TiposEquipo",
            column: "Nombre",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_UsuariosSistema_NombreUsuario",
            schema: "dbo",
            table: "UsuariosSistema",
            column: "NombreUsuario",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "DetallesPrestamo",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "ComponentesEquipo",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Prestamos",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Equipos",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Prestatarios",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "UsuariosSistema",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "TiposEquipo",
            schema: "dbo");
    }
}
