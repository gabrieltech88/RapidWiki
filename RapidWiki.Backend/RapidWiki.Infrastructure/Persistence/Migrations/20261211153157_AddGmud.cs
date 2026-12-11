using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RapidWiki.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddGmud : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Gerente",
                table: "Usuarios",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "Gmuds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Codigo = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Titulo = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Prioridade = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    SolicitanteId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OQueSeraFeito = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Justificativa = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ProtocolosIxc = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AmbientesAfetados = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    HaveraIndisponibilidade = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    DuracaoIndisponibilidadeMinutos = table.Column<int>(type: "int", nullable: true),
                    ImpactaClientes = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    QuantidadeClientes = table.Column<int>(type: "int", nullable: true),
                    ObservacaoClientes = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Risco = table.Column<int>(type: "int", nullable: false),
                    RiscoExecucao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RiscoNaoImplementacao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InicioPrevisto = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    FimPrevisto = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Deadline = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    DataAlternativa = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    PrecisaBackup = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    BackupResponsavel = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    BackupEm = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ResponsavelTecnicoId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RecursosNecessarios = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AprovadorId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    AprovadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ParecerAprovacao = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    InicioReal = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    FimReal = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    Resultado = table.Column<int>(type: "int", nullable: true),
                    ObservacoesEncerramento = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ConcluidaEm = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    GmudOrigemId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    CriadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    AtualizadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gmuds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Gmuds_Gmuds_GmudOrigemId",
                        column: x => x.GmudOrigemId,
                        principalTable: "Gmuds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gmuds_Usuarios_AprovadorId",
                        column: x => x.AprovadorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gmuds_Usuarios_ResponsavelTecnicoId",
                        column: x => x.ResponsavelTecnicoId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Gmuds_Usuarios_SolicitanteId",
                        column: x => x.SolicitanteId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GmudComunicacoes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    GmudId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Ordem = table.Column<int>(type: "int", nullable: false),
                    Parte = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Contato = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Canal = table.Column<int>(type: "int", nullable: true),
                    Momento = table.Column<int>(type: "int", nullable: true),
                    Enviada = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    EnviadaEm = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    EnviadaPorId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GmudComunicacoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GmudComunicacoes_Gmuds_GmudId",
                        column: x => x.GmudId,
                        principalTable: "Gmuds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GmudComunicacoes_Usuarios_EnviadaPorId",
                        column: x => x.EnviadaPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GmudExecutores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    GmudId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UsuarioId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GmudExecutores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GmudExecutores_Gmuds_GmudId",
                        column: x => x.GmudId,
                        principalTable: "Gmuds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GmudExecutores_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GmudHistorico",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    GmudId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UsuarioId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Papel = table.Column<int>(type: "int", nullable: false),
                    Acao = table.Column<int>(type: "int", nullable: false),
                    StatusAnterior = table.Column<int>(type: "int", nullable: true),
                    StatusNovo = table.Column<int>(type: "int", nullable: false),
                    Comentario = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Data = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GmudHistorico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GmudHistorico_Gmuds_GmudId",
                        column: x => x.GmudId,
                        principalTable: "Gmuds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GmudHistorico_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GmudOcorrencias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    GmudId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Tipo = table.Column<int>(type: "int", nullable: false),
                    Descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DepartamentoId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    RegistradaPorId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RegistradaEm = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GmudOcorrencias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GmudOcorrencias_Departamentos_DepartamentoId",
                        column: x => x.DepartamentoId,
                        principalTable: "Departamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_GmudOcorrencias_Gmuds_GmudId",
                        column: x => x.GmudId,
                        principalTable: "Gmuds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GmudOcorrencias_Usuarios_RegistradaPorId",
                        column: x => x.RegistradaPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GmudPassos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    GmudId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Ordem = table.Column<int>(type: "int", nullable: false),
                    Descricao = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Responsavel = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ExecutadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ExecutadoPorId = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GmudPassos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GmudPassos_Gmuds_GmudId",
                        column: x => x.GmudId,
                        principalTable: "Gmuds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GmudPassos_Usuarios_ExecutadoPorId",
                        column: x => x.ExecutadoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "GmudValidadores",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    GmudId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    UsuarioId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    StatusValidacao = table.Column<int>(type: "int", nullable: false),
                    ObservacaoValidacao = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    ValidadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    StatusAvaliacao = table.Column<int>(type: "int", nullable: false),
                    ComentarioAvaliacao = table.Column<string>(type: "longtext", nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AvaliadoEm = table.Column<DateTime>(type: "datetime(6)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GmudValidadores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GmudValidadores_Gmuds_GmudId",
                        column: x => x.GmudId,
                        principalTable: "Gmuds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_GmudValidadores_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_GmudComunicacoes_EnviadaPorId",
                table: "GmudComunicacoes",
                column: "EnviadaPorId");

            migrationBuilder.CreateIndex(
                name: "IX_GmudComunicacoes_GmudId",
                table: "GmudComunicacoes",
                column: "GmudId");

            migrationBuilder.CreateIndex(
                name: "IX_GmudExecutores_GmudId_UsuarioId",
                table: "GmudExecutores",
                columns: new[] { "GmudId", "UsuarioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GmudExecutores_UsuarioId",
                table: "GmudExecutores",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_GmudHistorico_GmudId_Data",
                table: "GmudHistorico",
                columns: new[] { "GmudId", "Data" });

            migrationBuilder.CreateIndex(
                name: "IX_GmudHistorico_UsuarioId",
                table: "GmudHistorico",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_GmudOcorrencias_DepartamentoId",
                table: "GmudOcorrencias",
                column: "DepartamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_GmudOcorrencias_GmudId",
                table: "GmudOcorrencias",
                column: "GmudId");

            migrationBuilder.CreateIndex(
                name: "IX_GmudOcorrencias_RegistradaPorId",
                table: "GmudOcorrencias",
                column: "RegistradaPorId");

            migrationBuilder.CreateIndex(
                name: "IX_GmudPassos_ExecutadoPorId",
                table: "GmudPassos",
                column: "ExecutadoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_GmudPassos_GmudId",
                table: "GmudPassos",
                column: "GmudId");

            migrationBuilder.CreateIndex(
                name: "IX_Gmuds_AprovadorId",
                table: "Gmuds",
                column: "AprovadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Gmuds_Codigo",
                table: "Gmuds",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gmuds_GmudOrigemId",
                table: "Gmuds",
                column: "GmudOrigemId");

            migrationBuilder.CreateIndex(
                name: "IX_Gmuds_InicioPrevisto",
                table: "Gmuds",
                column: "InicioPrevisto");

            migrationBuilder.CreateIndex(
                name: "IX_Gmuds_ResponsavelTecnicoId",
                table: "Gmuds",
                column: "ResponsavelTecnicoId");

            migrationBuilder.CreateIndex(
                name: "IX_Gmuds_SolicitanteId",
                table: "Gmuds",
                column: "SolicitanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Gmuds_Status",
                table: "Gmuds",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_GmudValidadores_GmudId_UsuarioId",
                table: "GmudValidadores",
                columns: new[] { "GmudId", "UsuarioId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_GmudValidadores_UsuarioId",
                table: "GmudValidadores",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GmudComunicacoes");

            migrationBuilder.DropTable(
                name: "GmudExecutores");

            migrationBuilder.DropTable(
                name: "GmudHistorico");

            migrationBuilder.DropTable(
                name: "GmudOcorrencias");

            migrationBuilder.DropTable(
                name: "GmudPassos");

            migrationBuilder.DropTable(
                name: "GmudValidadores");

            migrationBuilder.DropTable(
                name: "Gmuds");

            migrationBuilder.DropColumn(
                name: "Gerente",
                table: "Usuarios");
        }
    }
}
