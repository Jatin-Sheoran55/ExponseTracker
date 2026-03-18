using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistence.Migrations
{
    /// <inheritdoc />
    public partial class carttableid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Carts");

            migrationBuilder.AddColumn<int>(
                name: "TableId",
                table: "Carts",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Carts_TableId",
                table: "Carts",
                column: "TableId");

            migrationBuilder.AddForeignKey(
                name: "FK_Carts_Tables_TableId",
                table: "Carts",
                column: "TableId",
                principalTable: "Tables",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Carts_Tables_TableId",
                table: "Carts");

            migrationBuilder.DropIndex(
                name: "IX_Carts_TableId",
                table: "Carts");

            migrationBuilder.DropColumn(
                name: "TableId",
                table: "Carts");

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Carts",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
