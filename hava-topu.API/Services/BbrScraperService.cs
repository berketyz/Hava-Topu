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
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
        _httpClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,*/*;q=0.8");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
    }

    // =========================================================================
    // 1. PUAN DURUMU (STANDINGS)
    // =========================================================================
    public async Task<string> ScrapeStandingsAsync(int year)
    {
        string url = $"https://www.basketball-reference.com/leagues/NBA_{year}_standings.html";
        Console.WriteLine($"[INFO] Puan durumu: {url}");
        
        string html = await FetchHtmlWithRetryAsync(url);
        if (html.StartsWith("ERROR:")) return html; 

        string c1 = "<" + "!--"; string c2 = "-" + "->";
        html = html.Replace(c1, "").Replace(c2, "");

        var doc = new HtmlDocument(); doc.LoadHtml(html);
        var standingsList = new List<TeamStanding>();
        DateTime now = DateTime.UtcNow;

        ExtractConference(doc, "E", year, now, standingsList);
        ExtractConference(doc, "W", year, now, standingsList);

        if (!standingsList.Any()) return "HATA: Tablolar bulunamadı.";

        await _context.TeamStandings.AddRangeAsync(standingsList);
        await _context.SaveChangesAsync();

        return $"{standingsList.Count} takım kaydedildi.";
    }

    private void ExtractConference(HtmlDocument doc, string confCode, int year, DateTime date, List<TeamStanding> list)
    {
        var table = doc.DocumentNode.SelectSingleNode($"//table[@id='confs_standings_{confCode}']");
        if (table == null) table = doc.DocumentNode.SelectSingleNode("//table[@id='expanded_standings']");
        if (table == null) return;

        var rows = table.SelectNodes("tbody/tr");
        if (rows == null) return;

        foreach (var row in rows)
        {
            if (row.HasClass("thead")) continue;
            var nameNode = row.SelectSingleNode("*[@data-stat='team_name']/a");
            if (nameNode == null) continue;

            string teamName = nameNode.InnerText;
            string teamCode = nameNode.GetAttributeValue("href", "").Split('/')[2]; 
            
            var rankNode = row.SelectSingleNode("*[@data-stat='ranker']");
            int rank = rankNode != null && int.TryParse(rankNode.InnerText, out int r) ? r : 0;

            list.Add(new TeamStanding
            {
                ScrapeDate = date, Season = year, Conference = confCode == "E" ? "East" : "West",
                TeamName = teamName, TeamCode = teamCode, Rank = rank,
                Wins = GetVal(row, "wins"), Losses = GetVal(row, "losses"),
                WinPct = GetD(row, "win_loss_pct"), GamesBehind = GetD(row, "gb"),
                PointsPerGame = GetD(row, "pts_per_g"), OppPointsPerGame = GetD(row, "opp_pts_per_g"),
                Streak = GetStr(row, "streak")
            });
        }
    }

    // =========================================================================
    // 2. GÜNCEL MAÇLAR VE OYUNCULAR (Scrape-Multiple-Months)
    // =========================================================================
    public async Task<string> ScrapeMonthsAsync(int year, List<Models.NbaMonth> months)
    {
        int totalProcessed = 0;
        var logMessages = new List<string>();

        foreach (var monthEnum in months)
        {
            string month = monthEnum.ToString().ToLower();
            string scheduleUrl = $"https://www.basketball-reference.com/leagues/NBA_{year}_games-{month}.html";
            Console.WriteLine($"[INFO] {month} taranıyor: {scheduleUrl}");

            string htmlContent = await FetchHtmlWithRetryAsync(scheduleUrl);
            if (htmlContent.StartsWith("ERROR:")) { logMessages.Add($"{month} ERİŞİM HATASI"); continue; }

            var doc = new HtmlDocument(); doc.LoadHtml(htmlContent);
            var boxScoreLinks = doc.DocumentNode.SelectNodes("//td[@data-stat='box_score_text']/a");

            if (boxScoreLinks == null) { logMessages.Add($"{month}: Maç yok."); continue; }

            foreach (var linkNode in boxScoreLinks)
            {
                string relativeUrl = linkNode.GetAttributeValue("href", "");
                string fullUrl = $"https://www.basketball-reference.com{relativeUrl}";
                string fileName = relativeUrl.Split('/').Last().Replace(".html", ""); 
                if (fileName.Length < 9) continue;

                string datePart = fileName.Substring(0, 8); 
                string homeTeamRef = fileName.Substring(9); 

                bool success = await ProcessGameAsync(fullUrl, datePart, homeTeamRef, year);
                if (success) {
                    totalProcessed++;
                    Console.WriteLine("      ...Bekleniyor (3sn)...");
                    await Task.Delay(3000); 
                }
            }
        }
        await _context.SaveChangesAsync();
        return logMessages.Any() ? $"{totalProcessed} maç işlendi. NOTLAR: {string.Join(" | ", logMessages)}" : $"{totalProcessed} maç başarıyla işlendi.";
    }

    private async Task<bool> ProcessGameAsync(string url, string dateStr, string homeRef, int season)
    {
        Console.WriteLine($"   -> Maç: {url}");
        string html = await FetchHtmlWithRetryAsync(url);
        if (html.StartsWith("ERROR:")) return false;
        
        string c1 = "<" + "!--"; string c2 = "-" + "->";
        html = html.Replace(c1, "").Replace(c2, "");
        var doc = new HtmlDocument(); doc.LoadHtml(html);

        var teamLinks = doc.DocumentNode.SelectNodes("//div[@class='scorebox']//strong/a");
        if (teamLinks == null || teamLinks.Count < 2) return false;
        string awayRef = teamLinks[0].GetAttributeValue("href", "").Split('/')[2];
        
        DateTime date = DateTime.ParseExact(dateStr, "yyyyMMdd", null);
        string customId = $"{date:ddMMyy}_{awayRef}vs{homeRef}";

        if (await _context.GamesCurrent.AnyAsync(x => x.Id == customId)) {
            Console.WriteLine($"      [ATLANDI] {customId}"); return false; 
        }

        var game = new GameCurrent
        {
            Id = customId, GameDate = date.ToUniversalTime(), Season = season.ToString(),
            GameType = "Regular", HomeTeamCode = homeRef, AwayTeamCode = awayRef
        };
        
        ExtractScoreboxData(doc, game);
        ExtractLineScore(doc, game, homeRef, awayRef);
        ExtractFourFactors(doc, game, homeRef, awayRef);
        
        var homeTable = doc.DocumentNode.SelectSingleNode($"//table[@id='box-{homeRef}-game-basic']");
        var awayTable = doc.DocumentNode.SelectSingleNode($"//table[@id='box-{awayRef}-game-basic']");
        if (homeTable != null) PopulateTeamStats(game, homeTable.SelectSingleNode("tfoot/tr"), true);
        if (awayTable != null) PopulateTeamStats(game, awayTable.SelectSingleNode("tfoot/tr"), false);

        await _context.GamesCurrent.AddAsync(game);

        var homeAdv = doc.DocumentNode.SelectSingleNode($"//table[@id='box-{homeRef}-game-advanced']");
        var awayAdv = doc.DocumentNode.SelectSingleNode($"//table[@id='box-{awayRef}-game-advanced']");

        if (homeTable != null) await ExtractPlayersAsync(customId, homeRef, homeTable.SelectNodes("tbody/tr"), homeAdv?.SelectNodes("tbody/tr"));
        if (awayTable != null) await ExtractPlayersAsync(customId, awayRef, awayTable.SelectNodes("tbody/tr"), awayAdv?.SelectNodes("tbody/tr"));

        Console.WriteLine($"      [KAYDEDİLDİ] {customId}");
        return true;
    }

    private async Task ExtractPlayersAsync(string gameId, string teamCode, HtmlNodeCollection basicRows, HtmlNodeCollection advancedRows)
    {
        if (basicRows == null) return;
        bool isStarter = true;

        foreach (var row in basicRows)
        {
            if (row.HasClass("thead")) { isStarter = false; continue; }
            var nameNode = row.SelectSingleNode("*[@data-stat='player']");
            if (nameNode == null) continue;
            
            string playerName = nameNode.InnerText;
            string bbrId = nameNode.GetAttributeValue("data-append-csv", ""); 
            
            int dbPlayerId = await GetOrCreatePlayerId(bbrId, playerName, teamCode);

            var mpNode = row.SelectSingleNode("td[@data-stat='mp']");
            if (mpNode == null || string.IsNullOrWhiteSpace(mpNode.InnerText)) continue;

            var p = new PlayerStatCurrent
            {
                GameId = gameId, TeamCode = teamCode, PlayerName = playerName, PlayerId = dbPlayerId,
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
                var advRow = advancedRows.FirstOrDefault(r => r.SelectSingleNode("*[@data-stat='player']")?.GetAttributeValue("data-append-csv", "") == bbrId);
                if (advRow != null) {
                    double GetD(string stat) { var cell = advRow.SelectSingleNode($"*[@data-stat='{stat}']"); return (cell != null && double.TryParse(cell.InnerText, out double v)) ? v : 0; }
                    p.TsPct = GetD("ts_pct"); p.UsgPct = GetD("usg_pct"); p.EfgPct = GetD("efg_pct"); 
                    p.ThreePar = GetD("fg3a_per_fga_pct"); p.Ftr = GetD("fta_per_fga_pct"); 
                    p.OrbPct = GetD("orb_pct"); p.DrbPct = GetD("drb_pct"); p.TrbPct = GetD("trb_pct"); 
                    p.AstPct = GetD("ast_pct"); p.StlPct = GetD("stl_pct"); p.BlkPct = GetD("blk_pct"); 
                    p.TovPct = GetD("tov_pct"); p.ORtg = GetD("off_rtg"); p.DRtg = GetD("def_rtg"); p.Bpm = GetD("bpm");
                }
            }
            _context.PlayerStatsCurrent.Add(p);
        }
    }

    private async Task<int> GetOrCreatePlayerId(string bbrId, string fullName, string currentTeamCode)
    {
        var player = await _context.Players.FirstOrDefaultAsync(p => p.BbrId == bbrId);
        if (player != null) 
        {
            if (player.CurrentTeamCode != currentTeamCode) {
                Console.WriteLine($"   [TAKAS] {player.FullName}: {player.CurrentTeamCode} -> {currentTeamCode}");
                player.CurrentTeamCode = currentTeamCode;
                player.NeedsProfileUpdate = true;
                await _context.SaveChangesAsync();
            }
            return player.Id;
        }
        var newPlayer = new Player { BbrId = bbrId, FullName = fullName, CurrentTeamCode = currentTeamCode, NeedsProfileUpdate = true };
        await _context.Players.AddAsync(newPlayer);
        await _context.SaveChangesAsync(); 
        return newPlayer.Id;
    }

    // =========================================================================
    // 3. OYUNCU BIO GÜNCELLEME (Scrape-Player-Bios)
    // =========================================================================
    public async Task<string> UpdatePlayerBiosAsync()
    {
        var playersToUpdate = await _context.Players.Where(p => p.NeedsProfileUpdate == true).Take(20).ToListAsync();
        if (!playersToUpdate.Any()) return "Güncellenecek oyuncu yok.";

        int successCount = 0;
        foreach (var player in playersToUpdate)
        {
            if (string.IsNullOrEmpty(player.BbrId)) continue;
            string firstLetter = player.BbrId.Substring(0, 1);
            string url = $"https://www.basketball-reference.com/players/{firstLetter}/{player.BbrId}.html";
            Console.WriteLine($"[INFO] Profil: {player.FullName}");

            string html = await FetchHtmlWithRetryAsync(url);
            if (html.StartsWith("ERROR")) continue;

            var doc = new HtmlDocument(); doc.LoadHtml(html);
            var metaDiv = doc.DocumentNode.SelectSingleNode("//div[@id='meta']");
            if (metaDiv == null) continue;
            string metaText = metaDiv.InnerText;

            if (string.IsNullOrEmpty(player.Position)) {
                var posMatch = Regex.Match(metaText, @"Position:\s*(.*?)(▪|Shoots|\n)");
                if (posMatch.Success) player.Position = posMatch.Groups[1].Value.Trim().TrimEnd('▪').Trim();
            }
            var shootsMatch = Regex.Match(metaText, @"Shoots:\s*(Right|Left)");
            if (shootsMatch.Success) player.Shoots = shootsMatch.Groups[1].Value;

            var heightMatch = Regex.Match(metaText, @"(\d+-\d+)");
            if (heightMatch.Success) player.Height = heightMatch.Groups[1].Value;
            var weightMatch = Regex.Match(metaText, @"(\d+)\s*lb");
            if (weightMatch.Success) player.Weight = weightMatch.Groups[1].Value;
            var birthNode = metaDiv.SelectSingleNode(".//span[@data-birth]");
            if (birthNode != null) player.BirthDate = birthNode.GetAttributeValue("data-birth", "");
            
            var teamNode = metaDiv.SelectSingleNode(".//a[contains(@href, '/teams/')]");
            if (teamNode != null) {
                var teamMatch = Regex.Match(teamNode.GetAttributeValue("href", ""), @"/teams/([A-Z0-9]+)/");
                if (teamMatch.Success) player.CurrentTeamCode = teamMatch.Groups[1].Value;
            }
            var numberMatch = Regex.Match(metaText, @"Uniform Number:\s*(\d+)");
            if (numberMatch.Success) player.JerseyNumber = numberMatch.Groups[1].Value;

            player.NeedsProfileUpdate = false; 
            successCount++;
            await Task.Delay(2000); 
        }
        await _context.SaveChangesAsync();
        return $"{successCount} oyuncu güncellendi.";
    }

    // =========================================================================
    // YARDIMCI METODLAR
    // =========================================================================
    private async Task<string> FetchHtmlWithRetryAsync(string url)
    {
        int r=0; while(r<3){ try{
            var res=await _httpClient.GetAsync(url);
            if(res.StatusCode==HttpStatusCode.OK) return await res.Content.ReadAsStringAsync();
            if(res.StatusCode==HttpStatusCode.TooManyRequests){ Console.WriteLine("!!! [429] 60sn Mola..."); await Task.Delay(60000); r++; continue; }
            return $"ERROR: {res.StatusCode}";
        }catch(Exception e){ return $"ERROR: {e.Message}"; } } return "ERROR: Timeout";
    }

    private int GetVal(HtmlNode node, string stat) { var cell = node.SelectSingleNode($"*[@data-stat='{stat}']"); return (cell != null && int.TryParse(cell.InnerText.Trim(), out int val)) ? val : 0; }
    private double GetD(HtmlNode node, string stat) { var cell = node.SelectSingleNode($"*[@data-stat='{stat}']"); return (cell != null && double.TryParse(cell.InnerText, out double v)) ? v : 0; }
    private string GetStr(HtmlNode node, string stat) { var cell = node.SelectSingleNode($"*[@data-stat='{stat}']"); return cell?.InnerText?.Trim() ?? string.Empty; }

    private void PopulateTeamStats(NbaMatchBase game, HtmlNode node, bool isHome) { 
        if(node==null) return; 
        if(isHome) { game.HomeFgm = GetVal(node,"fg"); game.HomeFga = GetVal(node,"fga"); game.HomeFg3m = GetVal(node,"fg3"); game.HomeFg3a = GetVal(node,"fg3a"); game.HomeFtm = GetVal(node,"ft"); game.HomeFta = GetVal(node,"fta"); game.HomeReb = GetVal(node,"trb"); game.HomeAst = GetVal(node,"ast"); game.HomeStl = GetVal(node,"stl"); game.HomeBlk = GetVal(node,"blk"); game.HomeTov = GetVal(node,"tov"); game.HomePf = GetVal(node,"pf"); } 
        else { game.AwayFgm = GetVal(node,"fg"); game.AwayFga = GetVal(node,"fga"); game.AwayFg3m = GetVal(node,"fg3"); game.AwayFg3a = GetVal(node,"fg3a"); game.AwayFtm = GetVal(node,"ft"); game.AwayFta = GetVal(node,"fta"); game.AwayReb = GetVal(node,"trb"); game.AwayAst = GetVal(node,"ast"); game.AwayStl = GetVal(node,"stl"); game.AwayBlk = GetVal(node,"blk"); game.AwayTov = GetVal(node,"tov"); game.AwayPf = GetVal(node,"pf"); }
    }
    private void ExtractScoreboxData(HtmlDocument doc, GameCurrent game) {
        var scores = doc.DocumentNode.SelectNodes("//div[@class='scorebox']//div[@class='score']");
        if(scores!=null && scores.Count>=2) { game.AwayScore=int.Parse(scores[0].InnerText); game.HomeScore=int.Parse(scores[1].InnerText); }
        var meta=doc.DocumentNode.SelectSingleNode("//div[@class='scorebox_meta']");
        if(meta!=null) { 
            var m=Regex.Match(meta.InnerText,@"Attendance:\s*([0-9,]+)"); if(m.Success) game.Attendance=int.Parse(m.Groups[1].Value.Replace(",",""));
            var t=Regex.Match(meta.InnerText,@"Time of Game:\s*(\d:\d{2})"); if(t.Success) game.Duration=t.Groups[1].Value;
        }
    }
    private void ExtractLineScore(HtmlDocument doc, GameCurrent game, string homeRef, string awayRef) {
        var t=doc.DocumentNode.SelectSingleNode("//table[@id='line_score']"); if(t==null)return;
        var h=t.SelectNodes("thead/tr/th"); int ot=0; if(h!=null){foreach(var x in h){if(x.InnerText.Contains("OT"))ot++;}} game.OvertimeCount=Math.Max(0,ot-4);
        var r=t.SelectNodes("tbody/tr"); if(r==null)return;
        foreach(var row in r){
            var link=row.SelectSingleNode("th/a")??row.SelectSingleNode("td/a");
            if(link==null)continue;
            bool isHome = link.GetAttributeValue("href","").Contains(homeRef);
            var cols=row.SelectNodes("td"); if(cols==null)continue;
            int GetCol(int i) => i<cols.Count-1 && int.TryParse(cols[i].InnerText,out int v)?v:0;
            if(isHome){game.HomeQ1=GetCol(0);game.HomeQ2=GetCol(1);game.HomeQ3=GetCol(2);game.HomeQ4=GetCol(3); for(int i=4;i<cols.Count-1;i++)game.HomeOT+=GetCol(i);}
            else{game.AwayQ1=GetCol(0);game.AwayQ2=GetCol(1);game.AwayQ3=GetCol(2);game.AwayQ4=GetCol(3); for(int i=4;i<cols.Count-1;i++)game.AwayOT+=GetCol(i);}
        }
    }
    private void ExtractFourFactors(HtmlDocument doc, GameCurrent game, string homeRef, string awayRef) {
        var t=doc.DocumentNode.SelectSingleNode("//table[@id='four_factors']"); if(t==null)return;
        var r=t.SelectNodes("tbody/tr"); if(r==null)return;
        foreach(var row in r){
            var link=row.SelectSingleNode("th/a"); if(link==null)continue;
            bool isHome=link.GetAttributeValue("href","").Contains(homeRef);
            double GetF(string s){var c=row.SelectSingleNode($"td[@data-stat='{s}']"); return c!=null&&double.TryParse(c.InnerText,out double v)?v:0;}
            if(isHome){game.HomePace=GetF("pace");game.HomeEfG=GetF("efg_pct");game.HomeTovPct=GetF("tov_pct");game.HomeOrbPct=GetF("orb_pct");game.HomeFtRate=GetF("ft_rate");game.HomeOffRtg=GetF("off_rtg");}
            else{game.AwayPace=GetF("pace");game.AwayEfG=GetF("efg_pct");game.AwayTovPct=GetF("tov_pct");game.AwayOrbPct=GetF("orb_pct");game.AwayFtRate=GetF("ft_rate");game.AwayOffRtg=GetF("off_rtg");}
        }
    }
}