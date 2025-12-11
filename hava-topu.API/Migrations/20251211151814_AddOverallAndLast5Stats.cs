using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace hava_topu.API.Migrations
{
    /// <inheritdoc />
    public partial class AddOverallAndLast5Stats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PlayerPerformancesLast5",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PlayerName = table.Column<string>(type: "text", nullable: false),
                    TeamCode = table.Column<string>(type: "text", nullable: false),
                    GamesPlayed = table.Column<int>(type: "integer", nullable: false),
                    MpAvg = table.Column<double>(type: "double precision", nullable: false),
                    PtsAvg = table.Column<double>(type: "double precision", nullable: false),
                    FgmAvg = table.Column<double>(type: "double precision", nullable: false),
                    FgaAvg = table.Column<double>(type: "double precision", nullable: false),
                    FgPct = table.Column<double>(type: "double precision", nullable: false),
                    Fg3mAvg = table.Column<double>(type: "double precision", nullable: false),
                    Fg3aAvg = table.Column<double>(type: "double precision", nullable: false),
                    Fg3Pct = table.Column<double>(type: "double precision", nullable: false),
                    Fg2mAvg = table.Column<double>(type: "double precision", nullable: false),
                    Fg2aAvg = table.Column<double>(type: "double precision", nullable: false),
                    Fg2Pct = table.Column<double>(type: "double precision", nullable: false),
                    FtmAvg = table.Column<double>(type: "double precision", nullable: false),
                    FtaAvg = table.Column<double>(type: "double precision", nullable: false),
                    FtPct = table.Column<double>(type: "double precision", nullable: false),
                    OrbAvg = table.Column<double>(type: "double precision", nullable: false),
                    DrbAvg = table.Column<double>(type: "double precision", nullable: false),
                    TrbAvg = table.Column<double>(type: "double precision", nullable: false),
                    AstAvg = table.Column<double>(type: "double precision", nullable: false),
                    StlAvg = table.Column<double>(type: "double precision", nullable: false),
                    BlkAvg = table.Column<double>(type: "double precision", nullable: false),
                    TovAvg = table.Column<double>(type: "double precision", nullable: false),
                    PfAvg = table.Column<double>(type: "double precision", nullable: false),
                    PlusMinusAvg = table.Column<double>(type: "double precision", nullable: false),
                    TsPctAvg = table.Column<double>(type: "double precision", nullable: false),
                    EfgPctAvg = table.Column<double>(type: "double precision", nullable: false),
                    UsgPctAvg = table.Column<double>(type: "double precision", nullable: false),
                    ORtgAvg = table.Column<double>(type: "double precision", nullable: false),
                    DRtgAvg = table.Column<double>(type: "double precision", nullable: false),
                    BpmAvg = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerPerformancesLast5", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerPerformancesOverall",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PlayerName = table.Column<string>(type: "text", nullable: false),
                    TeamCode = table.Column<string>(type: "text", nullable: false),
                    GamesPlayed = table.Column<int>(type: "integer", nullable: false),
                    MpAvg = table.Column<double>(type: "double precision", nullable: false),
                    PtsAvg = table.Column<double>(type: "double precision", nullable: false),
                    FgmAvg = table.Column<double>(type: "double precision", nullable: false),
                    FgaAvg = table.Column<double>(type: "double precision", nullable: false),
                    FgPct = table.Column<double>(type: "double precision", nullable: false),
                    Fg3mAvg = table.Column<double>(type: "double precision", nullable: false),
                    Fg3aAvg = table.Column<double>(type: "double precision", nullable: false),
                    Fg3Pct = table.Column<double>(type: "double precision", nullable: false),
                    Fg2mAvg = table.Column<double>(type: "double precision", nullable: false),
                    Fg2aAvg = table.Column<double>(type: "double precision", nullable: false),
                    Fg2Pct = table.Column<double>(type: "double precision", nullable: false),
                    FtmAvg = table.Column<double>(type: "double precision", nullable: false),
                    FtaAvg = table.Column<double>(type: "double precision", nullable: false),
                    FtPct = table.Column<double>(type: "double precision", nullable: false),
                    OrbAvg = table.Column<double>(type: "double precision", nullable: false),
                    DrbAvg = table.Column<double>(type: "double precision", nullable: false),
                    TrbAvg = table.Column<double>(type: "double precision", nullable: false),
                    AstAvg = table.Column<double>(type: "double precision", nullable: false),
                    StlAvg = table.Column<double>(type: "double precision", nullable: false),
                    BlkAvg = table.Column<double>(type: "double precision", nullable: false),
                    TovAvg = table.Column<double>(type: "double precision", nullable: false),
                    PfAvg = table.Column<double>(type: "double precision", nullable: false),
                    PlusMinusAvg = table.Column<double>(type: "double precision", nullable: false),
                    TsPctAvg = table.Column<double>(type: "double precision", nullable: false),
                    EfgPctAvg = table.Column<double>(type: "double precision", nullable: false),
                    UsgPctAvg = table.Column<double>(type: "double precision", nullable: false),
                    ORtgAvg = table.Column<double>(type: "double precision", nullable: false),
                    DRtgAvg = table.Column<double>(type: "double precision", nullable: false),
                    BpmAvg = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerPerformancesOverall", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamPerformancesLast5",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TeamCode = table.Column<string>(type: "text", nullable: false),
                    GamesPlayed = table.Column<int>(type: "integer", nullable: false),
                    OwnPtsAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFgmAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFgaAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFgPct = table.Column<double>(type: "double precision", nullable: false),
                    Own3PmAvg = table.Column<double>(type: "double precision", nullable: false),
                    Own3PaAvg = table.Column<double>(type: "double precision", nullable: false),
                    Own3PPct = table.Column<double>(type: "double precision", nullable: false),
                    Own2PmAvg = table.Column<double>(type: "double precision", nullable: false),
                    Own2PaAvg = table.Column<double>(type: "double precision", nullable: false),
                    Own2PPct = table.Column<double>(type: "double precision", nullable: false),
                    OwnFtmAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFtaAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFtPct = table.Column<double>(type: "double precision", nullable: false),
                    OwnAstAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnStlAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnBlkAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnTovAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnPfAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppPtsAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFgmAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFgaAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFgPct = table.Column<double>(type: "double precision", nullable: false),
                    Opp3PmAvg = table.Column<double>(type: "double precision", nullable: false),
                    Opp3PaAvg = table.Column<double>(type: "double precision", nullable: false),
                    Opp3PPct = table.Column<double>(type: "double precision", nullable: false),
                    Opp2PmAvg = table.Column<double>(type: "double precision", nullable: false),
                    Opp2PaAvg = table.Column<double>(type: "double precision", nullable: false),
                    Opp2PPct = table.Column<double>(type: "double precision", nullable: false),
                    OppFtmAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFtaAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFtPct = table.Column<double>(type: "double precision", nullable: false),
                    OppAstAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppStlAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppBlkAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppTovAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppPfAvg = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamPerformancesLast5", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamPerformancesOverall",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TeamCode = table.Column<string>(type: "text", nullable: false),
                    GamesPlayed = table.Column<int>(type: "integer", nullable: false),
                    OwnPtsAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFgmAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFgaAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFgPct = table.Column<double>(type: "double precision", nullable: false),
                    Own3PmAvg = table.Column<double>(type: "double precision", nullable: false),
                    Own3PaAvg = table.Column<double>(type: "double precision", nullable: false),
                    Own3PPct = table.Column<double>(type: "double precision", nullable: false),
                    Own2PmAvg = table.Column<double>(type: "double precision", nullable: false),
                    Own2PaAvg = table.Column<double>(type: "double precision", nullable: false),
                    Own2PPct = table.Column<double>(type: "double precision", nullable: false),
                    OwnFtmAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFtaAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnFtPct = table.Column<double>(type: "double precision", nullable: false),
                    OwnAstAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnStlAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnBlkAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnTovAvg = table.Column<double>(type: "double precision", nullable: false),
                    OwnPfAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppPtsAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFgmAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFgaAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFgPct = table.Column<double>(type: "double precision", nullable: false),
                    Opp3PmAvg = table.Column<double>(type: "double precision", nullable: false),
                    Opp3PaAvg = table.Column<double>(type: "double precision", nullable: false),
                    Opp3PPct = table.Column<double>(type: "double precision", nullable: false),
                    Opp2PmAvg = table.Column<double>(type: "double precision", nullable: false),
                    Opp2PaAvg = table.Column<double>(type: "double precision", nullable: false),
                    Opp2PPct = table.Column<double>(type: "double precision", nullable: false),
                    OppFtmAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFtaAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppFtPct = table.Column<double>(type: "double precision", nullable: false),
                    OppAstAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppStlAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppBlkAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppTovAvg = table.Column<double>(type: "double precision", nullable: false),
                    OppPfAvg = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamPerformancesOverall", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PlayerPerformancesLast5");

            migrationBuilder.DropTable(
                name: "PlayerPerformancesOverall");

            migrationBuilder.DropTable(
                name: "TeamPerformancesLast5");

            migrationBuilder.DropTable(
                name: "TeamPerformancesOverall");
        }
    }
}
