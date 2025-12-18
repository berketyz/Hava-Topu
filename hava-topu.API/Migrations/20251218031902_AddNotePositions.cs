using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hava_topu.API.Migrations
{
    /// <inheritdoc />
    public partial class AddNotePositions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "PositionX",
                table: "Notes",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "PositionY",
                table: "Notes",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PositionX",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "PositionY",
                table: "Notes");
        }
    }
}
