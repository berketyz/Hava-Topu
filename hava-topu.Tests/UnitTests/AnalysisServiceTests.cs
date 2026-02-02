using FluentAssertions;
using hava_topu.API.Data;
using hava_topu.API.Data.Entities;
using hava_topu.API.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace hava_topu.Tests.UnitTests;

public class AnalysisServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly AnalysisService _service;

    public AnalysisServiceTests()
    {
        // Setup InMemory Database for each test (isolated)
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new AppDbContext(options);
        _service = new AnalysisService(_context);
    }

    [Fact]
    public async Task CalculateTeamPerformancesAsync_Should_Return_Error_If_No_Games()
    {
        // Act
        var result = await _service.CalculateTeamPerformancesAsync();

        // Assert
        result.Should().Be("Hesaplanacak takım verisi bulunamadı.");
    }

    [Fact]
    public async Task CalculateTeamPerformancesAsync_Should_Calculate_Home_Away_Splits()
    {
        // Arrange
        var games = new List<GameCurrent>
        {
            new GameCurrent { Id = "1", HomeTeamCode = "LAL", AwayTeamCode = "BOS", HomeScore = 100, AwayScore = 90, GameDate = DateTime.UtcNow },
            new GameCurrent { Id = "2", HomeTeamCode = "BOS", AwayTeamCode = "LAL", HomeScore = 110, AwayScore = 105, GameDate = DateTime.UtcNow }
        };
        await _context.GamesCurrent.AddRangeAsync(games);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.CalculateTeamPerformancesAsync();

        // Assert
        // LAL: 1 Home (100 pts), 1 Away (105 pts)
        // BOS: 1 Away (90 pts), 1 Home (110 pts)
        
        var lalHome = await _context.TeamPerformances.FirstOrDefaultAsync(t => t.TeamCode == "LAL" && t.Location == "Home");
        lalHome.Should().NotBeNull();
        lalHome!.OwnPtsAvg.Should().Be(100);
        
        var bosAway = await _context.TeamPerformances.FirstOrDefaultAsync(t => t.TeamCode == "BOS" && t.Location == "Away");
        bosAway.Should().NotBeNull();
        bosAway!.OwnPtsAvg.Should().Be(90);
    }

    [Fact]
    public async Task CalculatePlayerPerformancesAsync_Should_Return_Error_If_No_Stats()
    {
        // Act
        var result = await _service.CalculatePlayerPerformancesAsync();

        // Assert
        result.Should().Be("Hesaplanacak oyuncu verisi bulunamadı.");
    }

    [Fact]
    public async Task CalculatePlayerPerformancesAsync_Should_Aggregate_Stats_Correctly()
    {
        // Arrange
        // Player: LeBron, Team: LAL
        // Game 1: 30 Pts, Home
        // Game 2: 20 Pts, Away
        var game1 = new GameCurrent { Id = "20240101_BOSvsLAL", GameDate = DateTime.UtcNow.AddDays(-5), HomeTeamCode = "LAL", AwayTeamCode = "BOS" };
        var game2 = new GameCurrent { Id = "20240103_LALvsMIA", GameDate = DateTime.UtcNow.AddDays(-2), HomeTeamCode = "MIA", AwayTeamCode = "LAL" };
        
        await _context.GamesCurrent.AddRangeAsync(game1, game2);

        var stats = new List<PlayerStatCurrent>
        {
            new PlayerStatCurrent { 
                GameId = game1.Id, PlayerName = "LeBron James", TeamCode = "LAL", Pts = 30, IsStarter = true,
                Fgm = 10, Fga = 20, MP = "35:00"
            },
            new PlayerStatCurrent { 
                GameId = game2.Id, PlayerName = "LeBron James", TeamCode = "LAL", Pts = 20, IsStarter = true,
                Fgm = 8, Fga = 16, MP = "30:00"
            }
        };
        await _context.PlayerStatsCurrent.AddRangeAsync(stats);
        await _context.SaveChangesAsync();

        // Act
        var result = await _service.CalculatePlayerPerformancesAsync();

        // Assert
        // Overall: (30+20)/2 = 25 PPG
        var overall = await _context.PlayerPerformancesOverall.FirstOrDefaultAsync(p => p.PlayerName == "LeBron James");
        overall.Should().NotBeNull();
        overall!.PtsAvg.Should().Be(25);
        overall!.GamesPlayed.Should().Be(2);

        // Location: Home (30 PPG), Away (20 PPG)
        var home = await _context.PlayerPerformancesByLocation.FirstOrDefaultAsync(p => p.PlayerName == "LeBron James" && p.Location == "Home");
        home.Should().NotBeNull();
        home!.PtsAvg.Should().Be(30);

        var away = await _context.PlayerPerformancesByLocation.FirstOrDefaultAsync(p => p.PlayerName == "LeBron James" && p.Location == "Away");
        away.Should().NotBeNull();
        away!.PtsAvg.Should().Be(20);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
