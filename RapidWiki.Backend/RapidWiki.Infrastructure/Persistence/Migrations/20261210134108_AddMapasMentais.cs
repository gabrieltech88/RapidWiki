using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RapidWiki.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMapasMentais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MapasMentais",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AutorId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    CriadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    PublicadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Titulo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descricao = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConteudoPublicado = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    VersaoPublicada = table.Column<long>(type: "bigint", nullable: false),
                    Versao = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapasMentais", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MapasMentais_Usuarios_AutorId",
                        column: x => x.AutorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MapaMentalDepartamentos",
                columns: table => new
                {
                    DepartamentoId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    MapaMentalId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapaMentalDepartamentos", x => new { x.DepartamentoId, x.MapaMentalId });
                    table.ForeignKey(
                        name: "FK_MapaMentalDepartamentos_Departamentos_DepartamentoId",
                        column: x => x.DepartamentoId,
                        principalTable: "Departamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MapaMentalDepartamentos_MapasMentais_MapaMentalId",
                        column: x => x.MapaMentalId,
                        principalTable: "MapasMentais",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MapasMentaisRascunhos",
                columns: table => new
                {
                    MapaMentalId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    EditorId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Titulo = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Descricao = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Conteudo = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CriadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapasMentaisRascunhos", x => x.MapaMentalId);
                    table.ForeignKey(
                        name: "FK_MapasMentaisRascunhos_MapasMentais_MapaMentalId",
                        column: x => x.MapaMentalId,
                        principalTable: "MapasMentais",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MapasMentaisRascunhos_Usuarios_EditorId",
                        column: x => x.EditorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "MapaMentalRascunhoDepartamentos",
                columns: table => new
                {
                    DepartamentoId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    MapaMentalId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MapaMentalRascunhoDepartamentos", x => new { x.DepartamentoId, x.MapaMentalId });
                    table.ForeignKey(
                        name: "FK_MapaMentalRascunhoDepartamentos_Departamentos_DepartamentoId",
                        column: x => x.DepartamentoId,
                        principalTable: "Departamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MapaMentalRascunhoDepartamentos_MapasMentaisRascunhos_MapaMe~",
                        column: x => x.MapaMentalId,
                        principalTable: "MapasMentaisRascunhos",
                        principalColumn: "MapaMentalId",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_MapaMentalDepartamentos_MapaMentalId",
                table: "MapaMentalDepartamentos",
                column: "MapaMentalId");

            migrationBuilder.CreateIndex(
                name: "IX_MapaMentalRascunhoDepartamentos_MapaMentalId",
                table: "MapaMentalRascunhoDepartamentos",
                column: "MapaMentalId");

            migrationBuilder.CreateIndex(
                name: "IX_MapasMentais_AutorId",
                table: "MapasMentais",
                column: "AutorId");

            migrationBuilder.CreateIndex(
                name: "IX_MapasMentais_PublicadoEm_Id",
                table: "MapasMentais",
                columns: new[] { "PublicadoEm", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_MapasMentaisRascunhos_AtualizadoEm_MapaMentalId",
                table: "MapasMentaisRascunhos",
                columns: new[] { "AtualizadoEm", "MapaMentalId" });

            migrationBuilder.CreateIndex(
                name: "IX_MapasMentaisRascunhos_EditorId",
                table: "MapasMentaisRascunhos",
                column: "EditorId");

            migrationBuilder.CreateIndex(
                name: "IX_MapasMentaisRascunhos_Id",
                table: "MapasMentaisRascunhos",
                column: "Id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MapaMentalDepartamentos");

            migrationBuilder.DropTable(
                name: "MapaMentalRascunhoDepartamentos");

            migrationBuilder.DropTable(
                name: "MapasMentaisRascunhos");

            migrationBuilder.DropTable(
                name: "MapasMentais");
        }
    }
}
