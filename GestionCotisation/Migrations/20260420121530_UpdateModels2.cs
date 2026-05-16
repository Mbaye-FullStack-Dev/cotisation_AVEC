using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionCotisation.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModels2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Member",
                table: "Member");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cotisation",
                table: "Cotisation");

            migrationBuilder.RenameTable(
                name: "Member",
                newName: "Members");

            migrationBuilder.RenameTable(
                name: "Cotisation",
                newName: "Cotisations");

            migrationBuilder.AddColumn<int>(
                name: "MemberId",
                table: "Cotisations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Members",
                table: "Members",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cotisations",
                table: "Cotisations",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Paiements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Montant = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DatePaiement = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MemberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paiements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paiements_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cotisations_MemberId",
                table: "Cotisations",
                column: "MemberId");

            migrationBuilder.CreateIndex(
                name: "IX_Paiements_MemberId",
                table: "Paiements",
                column: "MemberId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cotisations_Members_MemberId",
                table: "Cotisations",
                column: "MemberId",
                principalTable: "Members",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cotisations_Members_MemberId",
                table: "Cotisations");

            migrationBuilder.DropTable(
                name: "Paiements");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Members",
                table: "Members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Cotisations",
                table: "Cotisations");

            migrationBuilder.DropIndex(
                name: "IX_Cotisations_MemberId",
                table: "Cotisations");

            migrationBuilder.DropColumn(
                name: "MemberId",
                table: "Cotisations");

            migrationBuilder.RenameTable(
                name: "Members",
                newName: "Member");

            migrationBuilder.RenameTable(
                name: "Cotisations",
                newName: "Cotisation");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Member",
                table: "Member",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Cotisation",
                table: "Cotisation",
                column: "Id");
        }
    }
}
