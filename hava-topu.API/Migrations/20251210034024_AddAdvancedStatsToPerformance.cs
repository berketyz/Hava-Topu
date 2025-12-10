using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hava_topu.API.Migrations
{
    /// <inheritdoc />
    public partial class AddAdvancedStatsToPerformance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "BpmAvg",
                table: "PlayerPerformancesDetailed",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DRtgAvg",
                table: "PlayerPerformancesDetailed",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "EfgPctAvg",
                table: "PlayerPerformancesDetailed",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ORtgAvg",
                table: "PlayerPerformancesDetailed",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "TsPctAvg",
                table: "PlayerPerformancesDetailed",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "UsgPctAvg",
                table: "PlayerPerformancesDetailed",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "BpmAvg",
                table: "PlayerPerformancesByRole",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DRtgAvg",
                table: "PlayerPerformancesByRole",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "EfgPctAvg",
                table: "PlayerPerformancesByRole",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ORtgAvg",
                table: "PlayerPerformancesByRole",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "TsPctAvg",
                table: "PlayerPerformancesByRole",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "UsgPctAvg",
                table: "PlayerPerformancesByRole",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "BpmAvg",
                table: "PlayerPerformancesByLocation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "DRtgAvg",
                table: "PlayerPerformancesByLocation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "EfgPctAvg",
                table: "PlayerPerformancesByLocation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "ORtgAvg",
                table: "PlayerPerformancesByLocation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "TsPctAvg",
                table: "PlayerPerformancesByLocation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "UsgPctAvg",
                table: "PlayerPerformancesByLocation",
                type: "double precision",
                nullable: false,
                defaultValue: 0.0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BpmAvg",
                table: "PlayerPerformancesDetailed");

            migrationBuilder.DropColumn(
                name: "DRtgAvg",
                table: "PlayerPerformancesDetailed");

            migrationBuilder.DropColumn(
                name: "EfgPctAvg",
                table: "PlayerPerformancesDetailed");

            migrationBuilder.DropColumn(
                name: "ORtgAvg",
                table: "PlayerPerformancesDetailed");

            migrationBuilder.DropColumn(
                name: "TsPctAvg",
                table: "PlayerPerformancesDetailed");

            migrationBuilder.DropColumn(
                name: "UsgPctAvg",
                table: "PlayerPerformancesDetailed");

            migrationBuilder.DropColumn(
                name: "BpmAvg",
                table: "PlayerPerformancesByRole");

            migrationBuilder.DropColumn(
                name: "DRtgAvg",
                table: "PlayerPerformancesByRole");

            migrationBuilder.DropColumn(
                name: "EfgPctAvg",
                table: "PlayerPerformancesByRole");

            migrationBuilder.DropColumn(
                name: "ORtgAvg",
                table: "PlayerPerformancesByRole");

            migrationBuilder.DropColumn(
                name: "TsPctAvg",
                table: "PlayerPerformancesByRole");

            migrationBuilder.DropColumn(
                name: "UsgPctAvg",
                table: "PlayerPerformancesByRole");

            migrationBuilder.DropColumn(
                name: "BpmAvg",
                table: "PlayerPerformancesByLocation");

            migrationBuilder.DropColumn(
                name: "DRtgAvg",
                table: "PlayerPerformancesByLocation");

            migrationBuilder.DropColumn(
                name: "EfgPctAvg",
                table: "PlayerPerformancesByLocation");

            migrationBuilder.DropColumn(
                name: "ORtgAvg",
                table: "PlayerPerformancesByLocation");

            migrationBuilder.DropColumn(
                name: "TsPctAvg",
                table: "PlayerPerformancesByLocation");

            migrationBuilder.DropColumn(
                name: "UsgPctAvg",
                table: "PlayerPerformancesByLocation");
        }
    }
}
