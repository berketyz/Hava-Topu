using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace hava_topu.API.Migrations
{
    /// <inheritdoc />
    public partial class FinalStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GamesCurrent",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    GameDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Season = table.Column<string>(type: "text", nullable: false),
                    GameType = table.Column<string>(type: "text", nullable: false),
                    Attendance = table.Column<int>(type: "integer", nullable: false),
                    OvertimeCount = table.Column<int>(type: "integer", nullable: false),
                    Duration = table.Column<string>(type: "text", nullable: false),
                    HomeTeamCode = table.Column<string>(type: "text", nullable: false),
                    AwayTeamCode = table.Column<string>(type: "text", nullable: false),
                    HomeScore = table.Column<int>(type: "integer", nullable: false),
                    AwayScore = table.Column<int>(type: "integer", nullable: false),
                    HomeQ1 = table.Column<int>(type: "integer", nullable: false),
                    HomeQ2 = table.Column<int>(type: "integer", nullable: false),
                    HomeQ3 = table.Column<int>(type: "integer", nullable: false),
                    HomeQ4 = table.Column<int>(type: "integer", nullable: false),
                    HomeOT = table.Column<int>(type: "integer", nullable: false),
                    AwayQ1 = table.Column<int>(type: "integer", nullable: false),
                    AwayQ2 = table.Column<int>(type: "integer", nullable: false),
                    AwayQ3 = table.Column<int>(type: "integer", nullable: false),
                    AwayQ4 = table.Column<int>(type: "integer", nullable: false),
                    AwayOT = table.Column<int>(type: "integer", nullable: false),
                    HomePace = table.Column<double>(type: "double precision", nullable: false),
                    HomeEfG = table.Column<double>(type: "double precision", nullable: false),
                    HomeTovPct = table.Column<double>(type: "double precision", nullable: false),
                    HomeOrbPct = table.Column<double>(type: "double precision", nullable: false),
                    HomeFtRate = table.Column<double>(type: "double precision", nullable: false),
                    HomeOffRtg = table.Column<double>(type: "double precision", nullable: false),
                    AwayPace = table.Column<double>(type: "double precision", nullable: false),
                    AwayEfG = table.Column<double>(type: "double precision", nullable: false),
                    AwayTovPct = table.Column<double>(type: "double precision", nullable: false),
                    AwayOrbPct = table.Column<double>(type: "double precision", nullable: false),
                    AwayFtRate = table.Column<double>(type: "double precision", nullable: false),
                    AwayOffRtg = table.Column<double>(type: "double precision", nullable: false),
                    HomeFgm = table.Column<int>(type: "integer", nullable: false),
                    HomeFga = table.Column<int>(type: "integer", nullable: false),
                    HomeFg3m = table.Column<int>(type: "integer", nullable: false),
                    HomeFg3a = table.Column<int>(type: "integer", nullable: false),
                    HomeFtm = table.Column<int>(type: "integer", nullable: false),
                    HomeFta = table.Column<int>(type: "integer", nullable: false),
                    HomeReb = table.Column<int>(type: "integer", nullable: false),
                    HomeAst = table.Column<int>(type: "integer", nullable: false),
                    HomeStl = table.Column<int>(type: "integer", nullable: false),
                    HomeBlk = table.Column<int>(type: "integer", nullable: false),
                    HomeTov = table.Column<int>(type: "integer", nullable: false),
                    HomePf = table.Column<int>(type: "integer", nullable: false),
                    AwayFgm = table.Column<int>(type: "integer", nullable: false),
                    AwayFga = table.Column<int>(type: "integer", nullable: false),
                    AwayFg3m = table.Column<int>(type: "integer", nullable: false),
                    AwayFg3a = table.Column<int>(type: "integer", nullable: false),
                    AwayFtm = table.Column<int>(type: "integer", nullable: false),
                    AwayFta = table.Column<int>(type: "integer", nullable: false),
                    AwayReb = table.Column<int>(type: "integer", nullable: false),
                    AwayAst = table.Column<int>(type: "integer", nullable: false),
                    AwayStl = table.Column<int>(type: "integer", nullable: false),
                    AwayBlk = table.Column<int>(type: "integer", nullable: false),
                    AwayTov = table.Column<int>(type: "integer", nullable: false),
                    AwayPf = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GamesCurrent", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerPerformancesByLocation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Location = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("PK_PlayerPerformancesByLocation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerPerformancesByRole",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Role = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("PK_PlayerPerformancesByRole", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerPerformancesDetailed",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Location = table.Column<string>(type: "text", nullable: false),
                    Role = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("PK_PlayerPerformancesDetailed", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BbrId = table.Column<string>(type: "text", nullable: false),
                    FullName = table.Column<string>(type: "text", nullable: false),
                    Position = table.Column<string>(type: "text", nullable: true),
                    Height = table.Column<string>(type: "text", nullable: true),
                    Weight = table.Column<string>(type: "text", nullable: true),
                    BirthDate = table.Column<string>(type: "text", nullable: true),
                    Shoots = table.Column<string>(type: "text", nullable: true),
                    CurrentTeamCode = table.Column<string>(type: "text", nullable: true),
                    JerseyNumber = table.Column<string>(type: "text", nullable: true),
                    NeedsProfileUpdate = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerSeasonStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Season = table.Column<int>(type: "integer", nullable: false),
                    PlayerId = table.Column<int>(type: "integer", nullable: true),
                    BbrId = table.Column<string>(type: "text", nullable: false),
                    PlayerName = table.Column<string>(type: "text", nullable: false),
                    Age = table.Column<string>(type: "text", nullable: false),
                    Team = table.Column<string>(type: "text", nullable: false),
                    Pos = table.Column<string>(type: "text", nullable: false),
                    G = table.Column<int>(type: "integer", nullable: false),
                    GS = table.Column<int>(type: "integer", nullable: false),
                    MP = table.Column<double>(type: "double precision", nullable: false),
                    Fgm = table.Column<double>(type: "double precision", nullable: false),
                    Fga = table.Column<double>(type: "double precision", nullable: false),
                    FgPct = table.Column<double>(type: "double precision", nullable: false),
                    Fg3m = table.Column<double>(type: "double precision", nullable: false),
                    Fg3a = table.Column<double>(type: "double precision", nullable: false),
                    Fg3Pct = table.Column<double>(type: "double precision", nullable: false),
                    Fg2m = table.Column<double>(type: "double precision", nullable: false),
                    Fg2a = table.Column<double>(type: "double precision", nullable: false),
                    Fg2Pct = table.Column<double>(type: "double precision", nullable: false),
                    EfgPct = table.Column<double>(type: "double precision", nullable: false),
                    Ftm = table.Column<double>(type: "double precision", nullable: false),
                    Fta = table.Column<double>(type: "double precision", nullable: false),
                    FtPct = table.Column<double>(type: "double precision", nullable: false),
                    Orb = table.Column<double>(type: "double precision", nullable: false),
                    Drb = table.Column<double>(type: "double precision", nullable: false),
                    Trb = table.Column<double>(type: "double precision", nullable: false),
                    Ast = table.Column<double>(type: "double precision", nullable: false),
                    Stl = table.Column<double>(type: "double precision", nullable: false),
                    Blk = table.Column<double>(type: "double precision", nullable: false),
                    Tov = table.Column<double>(type: "double precision", nullable: false),
                    Pf = table.Column<double>(type: "double precision", nullable: false),
                    Pts = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerSeasonStats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerStatsCurrent",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameId = table.Column<string>(type: "text", nullable: false),
                    TeamCode = table.Column<string>(type: "text", nullable: false),
                    PlayerName = table.Column<string>(type: "text", nullable: false),
                    PlayerId = table.Column<int>(type: "integer", nullable: false),
                    MP = table.Column<string>(type: "text", nullable: false),
                    IsStarter = table.Column<bool>(type: "boolean", nullable: false),
                    Fgm = table.Column<int>(type: "integer", nullable: false),
                    Fga = table.Column<int>(type: "integer", nullable: false),
                    Fg3m = table.Column<int>(type: "integer", nullable: false),
                    Fg3a = table.Column<int>(type: "integer", nullable: false),
                    Ftm = table.Column<int>(type: "integer", nullable: false),
                    Fta = table.Column<int>(type: "integer", nullable: false),
                    Orb = table.Column<int>(type: "integer", nullable: false),
                    Drb = table.Column<int>(type: "integer", nullable: false),
                    Trb = table.Column<int>(type: "integer", nullable: false),
                    Ast = table.Column<int>(type: "integer", nullable: false),
                    Stl = table.Column<int>(type: "integer", nullable: false),
                    Blk = table.Column<int>(type: "integer", nullable: false),
                    Tov = table.Column<int>(type: "integer", nullable: false),
                    Pf = table.Column<int>(type: "integer", nullable: false),
                    Pts = table.Column<int>(type: "integer", nullable: false),
                    PlusMinus = table.Column<int>(type: "integer", nullable: false),
                    TsPct = table.Column<double>(type: "double precision", nullable: false),
                    EfgPct = table.Column<double>(type: "double precision", nullable: false),
                    ThreePar = table.Column<double>(type: "double precision", nullable: false),
                    Ftr = table.Column<double>(type: "double precision", nullable: false),
                    OrbPct = table.Column<double>(type: "double precision", nullable: false),
                    DrbPct = table.Column<double>(type: "double precision", nullable: false),
                    TrbPct = table.Column<double>(type: "double precision", nullable: false),
                    AstPct = table.Column<double>(type: "double precision", nullable: false),
                    StlPct = table.Column<double>(type: "double precision", nullable: false),
                    BlkPct = table.Column<double>(type: "double precision", nullable: false),
                    TovPct = table.Column<double>(type: "double precision", nullable: false),
                    UsgPct = table.Column<double>(type: "double precision", nullable: false),
                    ORtg = table.Column<double>(type: "double precision", nullable: false),
                    DRtg = table.Column<double>(type: "double precision", nullable: false),
                    Bpm = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerStatsCurrent", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PlayerStatsQuarterly",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    GameId = table.Column<string>(type: "text", nullable: false),
                    PlayerName = table.Column<string>(type: "text", nullable: false),
                    TeamCode = table.Column<string>(type: "text", nullable: false),
                    Quarter = table.Column<string>(type: "text", nullable: false),
                    Pts = table.Column<int>(type: "integer", nullable: false),
                    Reb = table.Column<int>(type: "integer", nullable: false),
                    Ast = table.Column<int>(type: "integer", nullable: false),
                    Fgm = table.Column<int>(type: "integer", nullable: false),
                    Fga = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlayerStatsQuarterly", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamPerformances",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TeamCode = table.Column<string>(type: "text", nullable: false),
                    Location = table.Column<string>(type: "text", nullable: false),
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
                    table.PrimaryKey("PK_TeamPerformances", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamSeasonStats",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Season = table.Column<int>(type: "integer", nullable: false),
                    TeamCode = table.Column<string>(type: "text", nullable: false),
                    Fgm = table.Column<double>(type: "double precision", nullable: false),
                    Fga = table.Column<double>(type: "double precision", nullable: false),
                    FgPct = table.Column<double>(type: "double precision", nullable: false),
                    Fg3m = table.Column<double>(type: "double precision", nullable: false),
                    Fg3a = table.Column<double>(type: "double precision", nullable: false),
                    Fg3Pct = table.Column<double>(type: "double precision", nullable: false),
                    Fg2m = table.Column<double>(type: "double precision", nullable: false),
                    Fg2a = table.Column<double>(type: "double precision", nullable: false),
                    Fg2Pct = table.Column<double>(type: "double precision", nullable: false),
                    Ftm = table.Column<double>(type: "double precision", nullable: false),
                    Fta = table.Column<double>(type: "double precision", nullable: false),
                    FtPct = table.Column<double>(type: "double precision", nullable: false),
                    Orb = table.Column<double>(type: "double precision", nullable: false),
                    Drb = table.Column<double>(type: "double precision", nullable: false),
                    Trb = table.Column<double>(type: "double precision", nullable: false),
                    Ast = table.Column<double>(type: "double precision", nullable: false),
                    Stl = table.Column<double>(type: "double precision", nullable: false),
                    Blk = table.Column<double>(type: "double precision", nullable: false),
                    Tov = table.Column<double>(type: "double precision", nullable: false),
                    Pf = table.Column<double>(type: "double precision", nullable: false),
                    Pts = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamSeasonStats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TeamStandings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ScrapeDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Season = table.Column<int>(type: "integer", nullable: false),
                    Conference = table.Column<string>(type: "text", nullable: false),
                    Rank = table.Column<int>(type: "integer", nullable: false),
                    TeamName = table.Column<string>(type: "text", nullable: false),
                    TeamCode = table.Column<string>(type: "text", nullable: false),
                    Wins = table.Column<int>(type: "integer", nullable: false),
                    Losses = table.Column<int>(type: "integer", nullable: false),
                    WinPct = table.Column<double>(type: "double precision", nullable: false),
                    GamesBehind = table.Column<double>(type: "double precision", nullable: false),
                    PointsPerGame = table.Column<double>(type: "double precision", nullable: false),
                    OppPointsPerGame = table.Column<double>(type: "double precision", nullable: false),
                    Streak = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TeamStandings", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GamesCurrent");

            migrationBuilder.DropTable(
                name: "PlayerPerformancesByLocation");

            migrationBuilder.DropTable(
                name: "PlayerPerformancesByRole");

            migrationBuilder.DropTable(
                name: "PlayerPerformancesDetailed");

            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "PlayerSeasonStats");

            migrationBuilder.DropTable(
                name: "PlayerStatsCurrent");

            migrationBuilder.DropTable(
                name: "PlayerStatsQuarterly");

            migrationBuilder.DropTable(
                name: "TeamPerformances");

            migrationBuilder.DropTable(
                name: "TeamSeasonStats");

            migrationBuilder.DropTable(
                name: "TeamStandings");
        }
    }
}
