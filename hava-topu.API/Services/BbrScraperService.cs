using HtmlAgilityPack;
using hava_topu.API.Data;
using hava_topu.API.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.RegularExpressions;

namespace hava_topu.API.Services;

public class BbrScraperService
{
    private readonly AppDbContext _context;
    private readonly HttpClient _httpClient;

    public BbrScraperService(AppDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
    }

    public async Task<string> ScrapeMonthsAsync(int year, List<Models.NbaMonth> months)
    {
        int totalProcessed = 0;
        var logMessages = new List<string>();

        foreach (var monthEnum in months)
        {
            string month = monthEnum.ToString().ToLower();
            string scheduleUrl = $"https://www.basketball-reference.com/leagues/NBA_{year}_games-{month}.html";
            Console.WriteLine($"[INFO] {month} ayı çekiliyor...");

            string htmlContent = await FetchHtmlWithRetryAsync(scheduleUrl);
            if (string.IsNullOrEmpty(htmlContent)) 
            {
                logMessages.Add($"{month}: Erişim hatası.");
                continue;
            }

            var doc = new HtmlDocument();
            doc.LoadHtml(htmlContent);
            var boxScoreLinks = doc.DocumentNode.SelectNodes("//td[@data-stat='box_score_text']/a");

            if (boxScoreLinks == null) continue;

            foreach (var linkNode in boxScoreLinks)
            {
                string relativeUrl = linkNode.GetAttributeValue("href", "");
                string fullUrl = $"https://www.basketball-reference.com{relativeUrl}";
                string fileName = relativeUrl.Split('/').Last().Replace(".html", ""); 
                if (fileName.Length < 9) continue;

                string datePart = fileName.Substring(0, 8); 
                string homeTeamRef = fileName.Substring(9); 

                bool success = await ProcessGameAsync(fullUrl, datePart, homeTeamRef, year);
                if (success) 
                {
                    totalProcessed++;
                    Console.WriteLine("      ...Bekleniyor (3sn)...");
                    await Task.Delay(3000); 
                }
            }
        }
        await _context.SaveChangesAsync();
        return $"{totalProcessed} maç işlendi.";
    }

    private async Task<bool> ProcessGameAsync(string url, string dateStr, string homeRef, int season)
    {
        Console.WriteLine($"   -> Maç işleniyor: {url}");
        string html = await FetchHtmlWithRetryAsync(url);
        if (string.IsNullOrEmpty(html)) return false;
        
        // --- GÜVENLİ DÜZELTME BURADA ---
        // Editörlerin silmemesi için stringleri birleştirerek oluşturuyoruz
        string commentStart = "<" + "!--"; 
        string commentEnd = "-" + "->";
        html = html.Replace(commentStart, "").Replace(commentEnd, "");
        // -------------------------------

        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // 1. TAKIMLARI BUL
        var teamLinks = doc.DocumentNode.SelectNodes("//div[@class='scorebox']//strong/a");
        if (teamLinks == null || teamLinks.Count < 2) return false;
        string awayRef = teamLinks[0].GetAttributeValue("href", "").Split('/')[2];
        
        // 2. ID OLUŞTUR
        DateTime date = DateTime.ParseExact(dateStr, "yyyyMMdd", null);
        string customId = $"{date:ddMMyy}_{awayRef}vs{homeRef}";

        if (await _context.GamesCurrent.AnyAsync(x => x.Id == customId)) {
            Console.WriteLine($"      [ATLANDI] {customId} zaten var."); return false; 
        }

        // 3. MAÇ NESNESİ
        var game = new GameCurrent
        {
            Id = customId,
            GameDate = date.ToUniversalTime(),
            Season = season.ToString(),
            GameType = "Regular",
            HomeTeamCode = homeRef,
            AwayTeamCode = awayRef
        };

        // 4. DETAYLARI ÇEK
        ExtractScoreboxData(doc, game);
        ExtractLineScore(doc, game, homeRef, awayRef);
        ExtractFourFactors(doc, game, homeRef, awayRef);

        // 5. TAKIM İSTATİSTİKLERİ
        var homeTable = doc.DocumentNode.SelectSingleNode($"//table[@id='box-{homeRef}-game-basic']");
        var awayTable = doc.DocumentNode.SelectSingleNode($"//table[@id='box-{awayRef}-game-basic']");
        
        if (homeTable != null) PopulateTeamStats(game, homeTable.SelectSingleNode("tfoot/tr"), true);
        if (awayTable != null) PopulateTeamStats(game, awayTable.SelectSingleNode("tfoot/tr"), false);

        await _context.GamesCurrent.AddAsync(game);

        // 6. OYUNCU İSTATİSTİKLERİ
        var homeAdvancedTable = doc.DocumentNode.SelectSingleNode($"//table[@id='box-{homeRef}-game-advanced']");
        var awayAdvancedTable = doc.DocumentNode.SelectSingleNode($"//table[@id='box-{awayRef}-game-advanced']");

        if (homeTable != null) 
            ExtractPlayers(customId, homeRef, homeTable.SelectNodes("tbody/tr"), homeAdvancedTable?.SelectNodes("tbody/tr"));
        
        if (awayTable != null) 
            ExtractPlayers(customId, awayRef, awayTable.SelectNodes("tbody/tr"), awayAdvancedTable?.SelectNodes("tbody/tr"));

        Console.WriteLine($"      [KAYDEDİLDİ] {customId} (OT: {game.OvertimeCount})");
        return true;
    }

    private void PopulateTeamStats(NbaMatchBase game, HtmlNode node, bool isHome)
    {
        if (node == null) return;
        if (isHome)
        {
            game.HomeFgm = GetVal(node, "fg"); game.HomeFga = GetVal(node, "fga");
            game.HomeFg3m = GetVal(node, "fg3"); game.HomeFg3a = GetVal(node, "fg3a");
            game.HomeFtm = GetVal(node, "ft"); game.HomeFta = GetVal(node, "fta");
            game.HomeReb = GetVal(node, "trb"); game.HomeAst = GetVal(node, "ast");
            game.HomeStl = GetVal(node, "stl"); game.HomeBlk = GetVal(node, "blk");
            game.HomeTov = GetVal(node, "tov"); game.HomePf = GetVal(node, "pf");
        }
        else
        {
            game.AwayFgm = GetVal(node, "fg"); game.AwayFga = GetVal(node, "fga");
            game.AwayFg3m = GetVal(node, "fg3"); game.AwayFg3a = GetVal(node, "fg3a");
            game.AwayFtm = GetVal(node, "ft"); game.AwayFta = GetVal(node, "fta");
            game.AwayReb = GetVal(node, "trb"); game.AwayAst = GetVal(node, "ast");
            game.AwayStl = GetVal(node, "stl"); game.AwayBlk = GetVal(node, "blk");
            game.AwayTov = GetVal(node, "tov"); game.AwayPf = GetVal(node, "pf");
        }
    }

    private void ExtractScoreboxData(HtmlDocument doc, GameCurrent game)
    {
        var scores = doc.DocumentNode.SelectNodes("//div[@class='scorebox']//div[@class='score']");
        if (scores != null && scores.Count >= 2)
        {
            game.AwayScore = int.Parse(scores[0].InnerText);
            game.HomeScore = int.Parse(scores[1].InnerText);
        }

        var scoreboxText = doc.DocumentNode.SelectSingleNode("//div[@class='scorebox_meta']");
        if (scoreboxText != null)
        {
            var match = Regex.Match(scoreboxText.InnerText, @"Attendance:\s*([0-9,]+)");
            if (match.Success)
                game.Attendance = int.Parse(match.Groups[1].Value.Replace(",", ""));
            
            var durationMatch = Regex.Match(scoreboxText.InnerText, @"Time of Game:\s*(\d:\d{2})");
            if (durationMatch.Success) game.Duration = durationMatch.Groups[1].Value;
        }
    }

    private void ExtractLineScore(HtmlDocument doc, GameCurrent game, string homeRef, string awayRef)
    {
        var table = doc.DocumentNode.SelectSingleNode("//table[@id='line_score']");
        if (table == null) return;

        var headers = table.SelectNodes("thead/tr/th");
        int qCount = 0;
        if (headers != null) {
            foreach(var th in headers) {
                if (int.TryParse(th.InnerText, out _)) qCount++;
                if (th.InnerText.Contains("OT")) qCount++;
            }
        }
        game.OvertimeCount = Math.Max(0, qCount - 4);

        var rows = table.SelectNodes("tbody/tr");
        if (rows == null) return;
        
        foreach(var row in rows)
        {
            var teamCell = row.SelectSingleNode("th/a") ?? row.SelectSingleNode("td/a");
            string rowTeam = teamCell?.GetAttributeValue("href", "").Split('/')[2] ?? "";
            
            bool isHome = rowTeam == homeRef;
            var cols = row.SelectNodes("td"); 
            
            if (cols != null)
            {
                int GetCol(int idx) => idx < cols.Count - 1 && int.TryParse(cols[idx].InnerText, out int v) ? v : 0;
                if (isHome) {
                    game.HomeQ1 = GetCol(0); game.HomeQ2 = GetCol(1); game.HomeQ3 = GetCol(2); game.HomeQ4 = GetCol(3);
                    for (int i = 4; i < cols.Count - 1; i++) game.HomeOT += GetCol(i);
                } else {
                    game.AwayQ1 = GetCol(0); game.AwayQ2 = GetCol(1); game.AwayQ3 = GetCol(2); game.AwayQ4 = GetCol(3);
                    for (int i = 4; i < cols.Count - 1; i++) game.AwayOT += GetCol(i);
                }
            }
        }
    }

    private void ExtractFourFactors(HtmlDocument doc, GameCurrent game, string homeRef, string awayRef)
    {
        var table = doc.DocumentNode.SelectSingleNode("//table[@id='four_factors']");
        if (table == null) return;
        var rows = table.SelectNodes("tbody/tr");
        if (rows == null) return;

        foreach (var row in rows)
        {
            var teamCell = row.SelectSingleNode("th/a");
            string rowTeam = teamCell?.GetAttributeValue("href", "").Split('/')[2] ?? "";
            bool isHome = rowTeam == homeRef;

            double GetF(string stat) {
                var cell = row.SelectSingleNode($"td[@data-stat='{stat}']");
                return (cell != null && double.TryParse(cell.InnerText, out double v)) ? v : 0;
            }

            if (isHome) {
                game.HomePace = GetF("pace"); game.HomeEfG = GetF("efg_pct"); game.HomeTovPct = GetF("tov_pct");
                game.HomeOrbPct = GetF("orb_pct"); game.HomeFtRate = GetF("ft_rate"); game.HomeOffRtg = GetF("off_rtg");
            } else {
                game.AwayPace = GetF("pace"); game.AwayEfG = GetF("efg_pct"); game.AwayTovPct = GetF("tov_pct");
                game.AwayOrbPct = GetF("orb_pct"); game.AwayFtRate = GetF("ft_rate"); game.AwayOffRtg = GetF("off_rtg");
            }
        }
    }

    private void ExtractPlayers(string gameId, string teamCode, HtmlNodeCollection basicRows, HtmlNodeCollection advancedRows)
    {
        if (basicRows == null) return;
        bool isStarter = true;

        foreach (var row in basicRows)
        {
            if (row.HasClass("thead")) { isStarter = false; continue; }

            var nameNode = row.SelectSingleNode("th[@data-stat='player']");
            if (nameNode == null) continue;
            string playerName = nameNode.InnerText;
            string playerId = nameNode.GetAttributeValue("data-append-csv", "");

            var mpNode = row.SelectSingleNode("td[@data-stat='mp']");
            if (mpNode == null || string.IsNullOrWhiteSpace(mpNode.InnerText)) continue;

            var p = new PlayerStatCurrent
            {
                GameId = gameId, TeamCode = teamCode, PlayerName = playerName,
                MP = mpNode.InnerText, IsStarter = isStarter,
                Fgm = GetVal(row, "fg"), Fga = GetVal(row, "fga"),
                Fg3m = GetVal(row, "fg3"), Fg3a = GetVal(row, "fg3a"),
                Ftm = GetVal(row, "ft"), Fta = GetVal(row, "fta"),
                Orb = GetVal(row, "orb"), Drb = GetVal(row, "drb"), Trb = GetVal(row, "trb"),
                Ast = GetVal(row, "ast"), Stl = GetVal(row, "stl"), Blk = GetVal(row, "blk"),
                Tov = GetVal(row, "tov"), Pf = GetVal(row, "pf"), Pts = GetVal(row, "pts"),
                PlusMinus = GetVal(row, "plus_minus")
            };

            if (advancedRows != null) {
                var advRow = advancedRows.FirstOrDefault(r => r.SelectSingleNode("th[@data-stat='player']")?.GetAttributeValue("data-append-csv", "") == playerId);
                if (advRow != null) {
                    double GetD(string stat) {
                        var cell = advRow.SelectSingleNode($"td[@data-stat='{stat}']");
                        return (cell != null && double.TryParse(cell.InnerText, out double v)) ? v : 0;
                    }
                    p.TsPct = GetD("ts_pct"); p.EfgPct = GetD("efg_pct"); p.ThreePar = GetD("fg3a_per_fga_pct"); 
                    p.Ftr = GetD("fta_per_fga_pct"); p.OrbPct = GetD("orb_pct"); p.DrbPct = GetD("drb_pct"); 
                    p.TrbPct = GetD("trb_pct"); p.AstPct = GetD("ast_pct"); p.StlPct = GetD("stl_pct"); 
                    p.BlkPct = GetD("blk_pct"); p.TovPct = GetD("tov_pct"); p.UsgPct = GetD("usg_pct");
                    p.ORtg = GetD("off_rtg"); p.DRtg = GetD("def_rtg"); p.Bpm = GetD("bpm");
                }
            }
            _context.PlayerStatsCurrent.Add(p);
        }
    }

    private int GetVal(HtmlNode node, string stat) 
    {
        var cell = node.SelectSingleNode($"td[@data-stat='{stat}']");
        return (cell != null && int.TryParse(cell.InnerText.Trim(), out int val)) ? val : 0;
    }

    private async Task<string> FetchHtmlWithRetryAsync(string url)
    {
        int retryCount = 0;
        int maxRetries = 3;
        while (retryCount < maxRetries)
        {
            try
            {
                var response = await _httpClient.GetAsync(url);
                if (response.StatusCode == HttpStatusCode.TooManyRequests)
                {
                    Console.WriteLine("!!! [UYARI] Site bizi durdurdu (429). 60 saniye mola...");
                    await Task.Delay(60000); 
                    retryCount++;
                    continue; 
                }
                response.EnsureSuccessStatusCode(); 
                return await response.Content.ReadAsStringAsync();
            }
            catch { return null; }
        }
        return null;
    }
}