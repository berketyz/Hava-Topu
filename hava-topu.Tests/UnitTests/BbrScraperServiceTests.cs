using FluentAssertions;
using hava_topu.API.Data;
using hava_topu.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace hava_topu.Tests.UnitTests;

public class BbrScraperServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<IHtmlService> _mockHtml;
    private readonly Mock<ILogger<BbrScraperService>> _mockLogger;
    private readonly BbrScraperService _service;

    public BbrScraperServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(x => x.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning))
            .Options;
        _context = new AppDbContext(options);
        
        _mockHtml = new Mock<IHtmlService>();
        _mockLogger = new Mock<ILogger<BbrScraperService>>();
        
        _service = new BbrScraperService(_context, _mockHtml.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task ScrapeStandingsAsync_Should_Parse_Html_And_Save_Standings()
    {
        // Arrange
        string fakeHtml = @"
<html>
<body>
    <table id='confs_standings_E'>
        <thead><tr><th>Header</th></tr></thead>
        <tbody>
            <tr>
                <th data-stat='team_name'><a href='/teams/BOS/2024.html'>Boston Celtics</a></th>
                <td data-stat='wins'>10</td>
                <td data-stat='losses'>2</td>
                <td data-stat='win_loss_pct'>.833</td>
                <td data-stat='gb'>0</td>
                <td data-stat='pts_per_g'>120.5</td>
                <td data-stat='opp_pts_per_g'>110.0</td>
                <td data-stat='streak'>W 2</td>
            </tr>
        </tbody>
    </table>
    <table id='confs_standings_W'>
        <tbody>
            <tr>
                <th data-stat='team_name'><a href='/teams/LAL/2024.html'>Los Angeles Lakers</a></th>
                <td data-stat='wins'>8</td>
                <td data-stat='losses'>4</td>
            </tr>
        </tbody>
    </table>
</body>
</html>";

        _mockHtml.Setup(x => x.GetHtmlAsync(It.IsAny<string>()))
            .ReturnsAsync(fakeHtml);

        // Act
        var result = await _service.ScrapeStandingsAsync(2024);

        // Assert
        result.Should().Contain("2 takım kaydedildi");
        
        var standings = await _context.TeamStandings.ToListAsync();
        standings.Should().HaveCount(2);
        
        var bos = await _context.TeamStandings.FirstAsync(t => t.TeamCode == "BOS");
        bos.Wins.Should().Be(10);
        bos.Conference.Should().Be("East");
        
        var lal = await _context.TeamStandings.FirstAsync(t => t.TeamCode == "LAL");
        lal.Wins.Should().Be(8);
        lal.Conference.Should().Be("West");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
