using hava_topu.API.Models;
using hava_topu.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace hava_topu.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NbaController : ControllerBase
{
    private readonly BbrScraperService _scraperService;
    private readonly AnalysisService _analysisService;

    public NbaController(BbrScraperService scraperService, AnalysisService analysisService)
    {
        _scraperService = scraperService;
        _analysisService = analysisService;
    }

    [HttpPost("scrape-standings")]
    public async Task<IActionResult> ScrapeStandings(int year)
    {
        var result = await _scraperService.ScrapeStandingsAsync(year);
        return Ok(result);
    }

    [HttpPost("scrape-multiple-months")]
    public async Task<IActionResult> ScrapeMultiple([FromBody] ScrapeRequest request)
    {
        if (request == null || request.Months == null || !request.Months.Any())
            return BadRequest("Lütfen geçerli bir yıl ve en az bir ay giriniz.");

        var result = await _scraperService.ScrapeMonthsAsync(request.Year, request.Months);
        return Ok(result);
    }

    [HttpPost("scrape-player-bios")]
    public async Task<IActionResult> ScrapePlayerBios()
    {
        var result = await _scraperService.UpdatePlayerBiosAsync();
        return Ok(result);
    }

    [HttpPost("calculate-performance")]
    public async Task<IActionResult> CalculatePerformance()
    {
        var teamResult = await _analysisService.CalculateTeamPerformancesAsync();
        var playerResult = await _analysisService.CalculatePlayerPerformancesAsync();
        return Ok(new { TeamAnalysis = teamResult, PlayerAnalysis = playerResult });
    }
}