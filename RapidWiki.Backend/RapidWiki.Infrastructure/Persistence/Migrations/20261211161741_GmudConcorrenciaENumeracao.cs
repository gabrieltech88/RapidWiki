using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RapidWiki.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class GmudConcorrenciaENumeracao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "Versao",
                table: "Gmuds",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateTable(
                name: "GmudSequencias",
                columns: table => new
                {
                    Ano = table.Column<int>(type: "int", nullable: false),
                    UltimoNumero = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GmudSequencias", x => x.Ano);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql("""
                INSERT INTO GmudSequencias (Ano, UltimoNumero)
                SELECT CAST(SUBSTRING(Codigo, 6, 4) AS UNSIGNED),
                       MAX(CAST(SUBSTRING(Codigo, 11) AS UNSIGNED))
                FROM Gmuds
                WHERE Codigo REGEXP '^GMUD-[0-9]{4}-[0-9]+$'
                GROUP BY CAST(SUBSTRING(Codigo, 6, 4) AS UNSIGNED)
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GmudSequencias");

            migrationBuilder.DropColumn(
                name: "Versao",
                table: "Gmuds");
        }
    }
}
