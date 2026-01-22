using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MinimalAPI.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGenares : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Computers_Orders_OrderId",
                table: "Computers");

            migrationBuilder.DropIndex(
                name: "IX_Computers_OrderId",
                table: "Computers");

            migrationBuilder.DropColumn(
                name: "OrderId",
                table: "Computers");

            migrationBuilder.AddColumn<string>(
                name: "ItemId",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ItemName",
                table: "Orders",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "GenareId",
                table: "Computers",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Genares",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Genares", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Genares");

            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "ItemName",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "GenareId",
                table: "Computers");

            migrationBuilder.AddColumn<int>(
                name: "OrderId",
                table: "Computers",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Computers_OrderId",
                table: "Computers",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_Computers_Orders_OrderId",
                table: "Computers",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");
        }
    }
}
