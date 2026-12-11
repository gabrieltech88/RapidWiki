using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RapidWiki.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddOperacoesColaborativas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MapasMentaisOperacoes",
                columns: table => new
                {
                    MapaMentalId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RevisaoId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AutorId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Versao = table.Column<long>(type: "bigint", nullable: false),
                    Assinatura = table.Column<string>(type: "varchar(64)", maxLength: 64, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConfirmadaEm = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapasMentaisOperacoes", x => new { x.MapaMentalId, x.RevisaoId, x.Id });
                    table.ForeignKey(
                        name: "FK_MapasMentaisOperacoes_MapasMentais_MapaMentalId",
                        column: x => x.MapaMentalId,
                        principalTable: "MapasMentais",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_MapasMentaisOperacoes_MapaMentalId_RevisaoId_Versao",
                table: "MapasMentaisOperacoes",
                columns: new[] { "MapaMentalId", "RevisaoId", "Versao" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MapasMentaisOperacoes");
        }
    }
}
