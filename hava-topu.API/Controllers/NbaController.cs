using hava_topu.API.Data; // AppDbContext için gerekli
using hava_topu.API.Models;
using hava_topu.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // ToListAsync için gerekli

namespace hava_topu.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NbaController : ControllerBase
{
    private readonly BbrScraperService _scraperService;
    private readonly AnalysisService _analysisService;
    private readonly AppDbContext _context; // <-- EKSİK OLAN BU SATIRDI

    // Constructor'a context'i de ekledik
    public NbaController(BbrScraperService scraperService, AnalysisService analysisService, AppDbContext context)
    {
        _scraperService = scraperService;
        _analysisService = analysisService;
        _context = context; // <-- ATAMAYI BURADA YAPTIK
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

    // =================================================================
    // GET ENDPOINTS (REACT İÇİN VERİ OKUMA)
    // =================================================================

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

    // =================================================================
    // 4. MAÇ SONUÇLARI VE DETAYLARI
    // =================================================================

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
        // 1. Maçın kendisi (Takım istatistikleri burada zaten var)
        var game = await _context.GamesCurrent
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == gameId);

        if (game == null) return NotFound("Maç bulunamadı.");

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
        // Not: Frontend'den "LeBron James" gibi isim gelebilir, bunu handle edelim.
        // Veya frontend'den direkt player.Id veya player.PlayerName göndeririz.
        // En garantisi PlayerName üzerinden gitmek (Player tablosundaki isimle eşleşmeli).
        
        // URL'den gelen 'LeBron James' stringi bozulmuş olabilir, decode edelim gerekirse.
        // Ancak basitçe 'PlayerName' ile arayalım.
        
        var logs = await _context.PlayerStatsCurrent
            .Where(p => p.PlayerName == playerSlug)
            .OrderByDescending(p => p.GameId) // GameId tarih içerdiği için sıralama işe yarar
            .Take(82) // Son 82 maç (1 sezon)
            .AsNoTracking()
            .ToListAsync();

        return Ok(logs);
    }
    
    // OYUNCU BİO BİLGİSİ (Boy, Kilo, Takım vb.)
    [HttpGet("player/bio/{playerName}")]
    public async Task<IActionResult> GetPlayerBio(string playerName)
    {
        var player = await _context.Players
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.FullName == playerName);
            
        return Ok(player);
    }
}