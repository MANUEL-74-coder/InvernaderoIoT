using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InvernaderoIoT.Migrations
{
    /// <inheritdoc />
    public partial class Inicial_CrearTablaLecturas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LecturasSensores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CultivoId = table.Column<int>(type: "integer", nullable: false),
                    TemperaturaAmbiental = table.Column<float>(type: "real", nullable: false),
                    HumedadAmbiental = table.Column<float>(type: "real", nullable: false),
                    HumedadSustrato = table.Column<float>(type: "real", nullable: false),
                    HumedadCanopia = table.Column<float>(type: "real", nullable: false),
                    HumedadSueloBajo = table.Column<float>(type: "real", nullable: false),
                    PhSustrato = table.Column<float>(type: "real", nullable: false),
                    Luminosidad = table.Column<float>(type: "real", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LecturasSensores", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LecturasSensores");
        }
    }
}
