using hava_topu.API.Data; 
using hava_topu.API.Models;
using hava_topu.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 

namespace hava_topu.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NbaController : ControllerBase
{
    private readonly BbrScraperService _scraperService;
    private readonly AnalysisService _analysisService;
    private readonly AppDbContext _context;


    public NbaController(BbrScraperService scraperService, AnalysisService analysisService, AppDbContext context)
    {
        _scraperService = scraperService;
        _analysisService = analysisService;
        _context = context; 
    }

    [HttpPost("scrape-standings")]
    public async Task<IActionResult> ScrapeStandings([FromQuery] int year)
    {
        if (year < 2000 || year > 2100)
            return BadRequest(new { error = "Invalid year", message = "Year must be between 2000 and 2100" });

        var result = await _scraperService.ScrapeStandingsAsync(year);
        return Ok(result);
    }

    [HttpPost("scrape-multiple-months")]
    public async Task<IActionResult> ScrapeMultiple([FromBody] ScrapeRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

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



    // 1. TAKIM ANALİZLERİ
    [HttpGet("teams/overall")]
    public async Task<IActionResult> GetTeamOverall() => Ok(await _context.TeamPerformancesOverall.AsNoTracking().ToListAsync());

    [HttpGet("teams/location")]
    public async Task<IActionResult> GetTeamLocation() => Ok(await _context.TeamPerformances.AsNoTracking().ToListAsync()); 

    [HttpGet("teams/last5")]
    public async Task<IActionResult> GetTeamLast5() => Ok(await _context.TeamPerformancesLast5.AsNoTracking().ToListAsync());

    // 2. OYUNCU ANALİZLERİ
    [HttpGet("players/overall")]
    public async Task<IActionResult> GetPlayerOverall() => Ok(await _context.PlayerPerformancesOverall.AsNoTracking().ToListAsync());

    [HttpGet("players/location")]
    public async Task<IActionResult> GetPlayerLocation() => Ok(await _context.PlayerPerformancesByLocation.AsNoTracking().ToListAsync());

    [HttpGet("players/role")]
    public async Task<IActionResult> GetPlayerRole() => Ok(await _context.PlayerPerformancesByRole.AsNoTracking().ToListAsync());

    [HttpGet("players/detailed")]
    public async Task<IActionResult> GetPlayerDetailed() => Ok(await _context.PlayerPerformancesDetailed.AsNoTracking().ToListAsync());

    [HttpGet("players/last5")]
    public async Task<IActionResult> GetPlayerLast5() => Ok(await _context.PlayerPerformancesLast5.AsNoTracking().ToListAsync());

    // 3. PUAN DURUMU
    [HttpGet("standings")]
    public async Task<IActionResult> GetStandings()
    {
        var maxDate = await _context.TeamStandings.MaxAsync(x => x.ScrapeDate);
        if (maxDate == default) return Ok(new List<object>()); 
        
        var data = await _context.TeamStandings
            .Where(x => x.ScrapeDate >= maxDate.AddMinutes(-1)) 
            .AsNoTracking()
            .ToListAsync();
            
        return Ok(data);
    }


    // A) Tüm Maçları Listele (Tarihe göre yeniden eskiye)
    [HttpGet("games")]
    public async Task<IActionResult> GetGames()
    {
        var games = await _context.GamesCurrent
            .AsNoTracking()
            .OrderByDescending(g => g.GameDate)
            .ToListAsync();
        return Ok(games);
    }

    // B) Tek Maçın Detayı (Takım Stats + Oyuncu Stats)
    [HttpGet("games/{gameId}")]
    public async Task<IActionResult> GetGameDetails(string gameId)
    {
        if (string.IsNullOrWhiteSpace(gameId))
            return BadRequest(new { error = "Invalid gameId", message = "GameId cannot be empty" });

        // 1. Maçın kendisi (Takım istatistikleri burada zaten var)
        var game = await _context.GamesCurrent
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == gameId);

        if (game == null) return NotFound(new { error = "Game not found", message = $"Game with id '{gameId}' was not found" });

        // 2. O Maçtaki Oyuncular
        var players = await _context.PlayerStatsCurrent
            .Where(p => p.GameId == gameId)
            .AsNoTracking()
            .ToListAsync();

        // 3. Paketi gönder
        return Ok(new { Game = game, Players = players });
    }

    // 5. TAKIM ÖZEL ENDPOINTLERİ
    [HttpGet("games/team/{teamCode}")]
    public async Task<IActionResult> GetGamesByTeam(string teamCode)
    {
        if (string.IsNullOrWhiteSpace(teamCode))
            return BadRequest(new { error = "Invalid teamCode", message = "TeamCode cannot be empty" });

        var games = await _context.GamesCurrent
            .AsNoTracking()
            .Where(g => g.HomeTeamCode == teamCode || g.AwayTeamCode == teamCode)
            .OrderByDescending(g => g.GameDate)
            .ToListAsync();
        return Ok(games);
    }

    // 6. OYUNCU DETAYI (GAME LOGS)
    [HttpGet("games/player/{playerSlug}")] // Örn: 'lebron-james' veya ID
    public async Task<IActionResult> GetPlayerGames(string playerSlug)
    {
        if (string.IsNullOrWhiteSpace(playerSlug))
            return BadRequest(new { error = "Invalid playerSlug", message = "PlayerSlug cannot be empty" });

        var logs = await _context.PlayerStatsCurrent
            .Where(p => p.PlayerName == playerSlug)
            .Take(82) 
            .AsNoTracking()
            .ToListAsync();

        // Get all game IDs
        var gameIds = logs.Select(l => l.GameId).Distinct().ToList();
        
        // Fetch matching games
        var games = await _context.GamesCurrent
            .Where(g => gameIds.Contains(g.Id))
            .AsNoTracking()
            .ToListAsync();
        
        var gameDict = games.ToDictionary(g => g.Id);

        // Join with games to get game dates
        var logsWithDates = logs.Select(log => 
        {
            var game = gameDict.GetValueOrDefault(log.GameId);
            return new 
            {
                Id = log.Id,
                GameId = log.GameId,
                TeamCode = log.TeamCode,
                PlayerName = log.PlayerName,
                PlayerId = log.PlayerId,
                MP = log.MP,
                IsStarter = log.IsStarter,
                Fgm = log.Fgm,
                Fga = log.Fga,
                Fg3m = log.Fg3m,
                Fg3a = log.Fg3a,
                Ftm = log.Ftm,
                Fta = log.Fta,
                Orb = log.Orb,
                Drb = log.Drb,
                Trb = log.Trb,
                Ast = log.Ast,
                Stl = log.Stl,
                Blk = log.Blk,
                Tov = log.Tov,
                Pf = log.Pf,
                Pts = log.Pts,
                PlusMinus = log.PlusMinus,
                TsPct = log.TsPct,
                EfgPct = log.EfgPct,
                ThreePar = log.ThreePar,
                Ftr = log.Ftr,
                OrbPct = log.OrbPct,
                DrbPct = log.DrbPct,
                TrbPct = log.TrbPct,
                AstPct = log.AstPct,
                StlPct = log.StlPct,
                BlkPct = log.BlkPct,
                TovPct = log.TovPct,
                UsgPct = log.UsgPct,
                ORtg = log.ORtg,
                DRtg = log.DRtg,
                Bpm = log.Bpm,
                GameDate = game?.GameDate
            };
        }).OrderByDescending(x => x.GameDate ?? DateTime.MinValue).ToList();

        return Ok(logsWithDates);
    }
    
    // OYUNCU BİO BİLGİSİ (Boy, Kilo, Takım vb.)
    [HttpGet("player/bio/{playerName}")]
    public async Task<IActionResult> GetPlayerBio(string playerName)
    {
        if (string.IsNullOrWhiteSpace(playerName))
            return BadRequest(new { error = "Invalid playerName", message = "PlayerName cannot be empty" });

        var player = await _context.Players
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.FullName == playerName);
            
        return Ok(player);
    }
}