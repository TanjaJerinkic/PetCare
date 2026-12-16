using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetCare.DAL.Data.Migrations
{
    /// <inheritdoc />
    public partial class PovezivanjeKorisnickihNaloga : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Zaposleni",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ApplicationUserId",
                table: "Klijenti",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Zaposleni_ApplicationUserId",
                table: "Zaposleni",
                column: "ApplicationUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Klijenti_ApplicationUserId",
                table: "Klijenti",
                column: "ApplicationUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Klijenti_AspNetUsers_ApplicationUserId",
                table: "Klijenti",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Zaposleni_AspNetUsers_ApplicationUserId",
                table: "Zaposleni",
                column: "ApplicationUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Klijenti_AspNetUsers_ApplicationUserId",
                table: "Klijenti");

            migrationBuilder.DropForeignKey(
                name: "FK_Zaposleni_AspNetUsers_ApplicationUserId",
                table: "Zaposleni");

            migrationBuilder.DropIndex(
                name: "IX_Zaposleni_ApplicationUserId",
                table: "Zaposleni");

            migrationBuilder.DropIndex(
                name: "IX_Klijenti_ApplicationUserId",
                table: "Klijenti");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Zaposleni");

            migrationBuilder.DropColumn(
                name: "ApplicationUserId",
                table: "Klijenti");
        }
    }
}
