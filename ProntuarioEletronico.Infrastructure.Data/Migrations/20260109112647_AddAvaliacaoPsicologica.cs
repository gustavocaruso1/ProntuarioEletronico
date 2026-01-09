using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProntuarioEletronico.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAvaliacaoPsicologica : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessaoTerapias_Pacientes_PacienteId",
                table: "SessaoTerapias");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SessaoTerapias",
                table: "SessaoTerapias");

            migrationBuilder.RenameTable(
                name: "SessaoTerapias",
                newName: "SessoesTerapias");

            migrationBuilder.RenameIndex(
                name: "IX_SessaoTerapias_PacienteId",
                table: "SessoesTerapias",
                newName: "IX_SessoesTerapias_PacienteId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SessoesTerapias",
                table: "SessoesTerapias",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "AvaliacoesPsicologicas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataAvaliacao = table.Column<DateTime>(type: "datetime", nullable: false),
                    Observacoes = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PacienteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AvaliacoesPsicologicas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AvaliacoesPsicologicas_Pacientes_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Pacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AvaliacoesPsicologicas_PacienteId",
                table: "AvaliacoesPsicologicas",
                column: "PacienteId");

            migrationBuilder.AddForeignKey(
                name: "FK_SessoesTerapias_Pacientes_PacienteId",
                table: "SessoesTerapias",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SessoesTerapias_Pacientes_PacienteId",
                table: "SessoesTerapias");

            migrationBuilder.DropTable(
                name: "AvaliacoesPsicologicas");

            migrationBuilder.DropPrimaryKey(
                name: "PK_SessoesTerapias",
                table: "SessoesTerapias");

            migrationBuilder.RenameTable(
                name: "SessoesTerapias",
                newName: "SessaoTerapias");

            migrationBuilder.RenameIndex(
                name: "IX_SessoesTerapias_PacienteId",
                table: "SessaoTerapias",
                newName: "IX_SessaoTerapias_PacienteId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_SessaoTerapias",
                table: "SessaoTerapias",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SessaoTerapias_Pacientes_PacienteId",
                table: "SessaoTerapias",
                column: "PacienteId",
                principalTable: "Pacientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
