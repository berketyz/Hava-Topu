using hava_topu.API.Data;
using hava_topu.API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace hava_topu.API.Services;

public class AnalysisService
{
    private readonly AppDbContext _context;

    public AnalysisService(AppDbContext context)
    {
        _context = context;
    }

    // --- 1. TAKIM ANALİZİ ---
    public async Task<string> CalculateTeamPerformancesAsync()
    {
        // Tabloyu temizle
        await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"TeamPerformances\" RESTART IDENTITY");

        var games = await _context.GamesCurrent.AsNoTracking().ToListAsync();
        if (!games.Any()) return "Hesaplanacak takım verisi bulunamadı.";

        var performanceList = new List<TeamPerformance>();

        // Takımları bul
        var allTeams = games.Select(g => g.HomeTeamCode)
                            .Union(games.Select(g => g.AwayTeamCode))
                            .Distinct()
                            .ToList();

        foreach (var team in allTeams)
        {
            // İç Saha Maçları
            var homeGames = games.Where(g => g.HomeTeamCode == team).ToList();
            if (homeGames.Any())
            {
                performanceList.Add(CalculateTeamStats(team, "Home", homeGames));
            }

            // Deplasman Maçları
            var awayGames = games.Where(g => g.AwayTeamCode == team).ToList();
            if (awayGames.Any())
            {
                performanceList.Add(CalculateTeamStats(team, "Away", awayGames));
            }
        }

        await _context.TeamPerformances.AddRangeAsync(performanceList);
        await _context.SaveChangesAsync();

        return $"Takım analizi tamamlandı. {performanceList.Count} satır oluşturuldu.";
    }

    // --- 2. OYUNCU ANALİZİ (GELİŞMİŞ) ---
    public async Task<string> CalculatePlayerPerformancesAsync()
    {
        // Tabloları temizle
        await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"PlayerPerformancesByLocation\" RESTART IDENTITY");
        await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"PlayerPerformancesByRole\" RESTART IDENTITY");
        await _context.Database.ExecuteSqlRawAsync("TRUNCATE TABLE \"PlayerPerformancesDetailed\" RESTART IDENTITY");

        // Tüm oyuncu istatistiklerini çek
        var stats = await _context.PlayerStatsCurrent.AsNoTracking().ToListAsync();
        if (!stats.Any()) return "Hesaplanacak oyuncu verisi bulunamadı.";

        // Listeleri hazırla
        var listLocation = new List<PlayerPerformanceLocation>();
        var listRole = new List<PlayerPerformanceStarter>();
        var listDetailed = new List<PlayerPerformanceDetailed>();

        // Oyuncu İsim + Takım Koduna göre grupla
        var playerGroups = stats.GroupBy(x => new { x.PlayerName, x.TeamCode }).ToList();

        foreach (var group in playerGroups)
        {
            var playerName = group.Key.PlayerName;
            var teamCode = group.Key.TeamCode;
            var allGames = group.ToList();

            // --- A) LOCATION TABLOSU (Home / Away) ---
            var homeGames = allGames.Where(x => x.GameId.EndsWith(teamCode)).ToList();
            var awayGames = allGames.Where(x => !x.GameId.EndsWith(teamCode)).ToList();

            if (homeGames.Any()) listLocation.Add(Calc<PlayerPerformanceLocation>(playerName, teamCode, homeGames, p => p.Location = "Home"));
            if (awayGames.Any()) listLocation.Add(Calc<PlayerPerformanceLocation>(playerName, teamCode, awayGames, p => p.Location = "Away"));

            // --- B) ROLE TABLOSU (Starter / Bench) ---
            var starterGames = allGames.Where(x => x.IsStarter).ToList();
            var benchGames = allGames.Where(x => !x.IsStarter).ToList();

            if (starterGames.Any()) listRole.Add(Calc<PlayerPerformanceStarter>(playerName, teamCode, starterGames, p => p.Role = "Starter"));
            if (benchGames.Any()) listRole.Add(Calc<PlayerPerformanceStarter>(playerName, teamCode, benchGames, p => p.Role = "Bench"));

            // --- C) DETAILED TABLOSU (Home-Starter / Home-Bench / Away-Starter / Away-Bench) ---
            var homeStart = homeGames.Where(x => x.IsStarter).ToList();
            var homeBench = homeGames.Where(x => !x.IsStarter).ToList();
            var awayStart = awayGames.Where(x => x.IsStarter).ToList();
            var awayBench = awayGames.Where(x => !x.IsStarter).ToList();

            if (homeStart.Any()) listDetailed.Add(Calc<PlayerPerformanceDetailed>(playerName, teamCode, homeStart, p => { p.Location="Home"; p.Role="Starter"; }));
            if (homeBench.Any()) listDetailed.Add(Calc<PlayerPerformanceDetailed>(playerName, teamCode, homeBench, p => { p.Location="Home"; p.Role="Bench"; }));
            if (awayStart.Any()) listDetailed.Add(Calc<PlayerPerformanceDetailed>(playerName, teamCode, awayStart, p => { p.Location="Away"; p.Role="Starter"; }));
            if (awayBench.Any()) listDetailed.Add(Calc<PlayerPerformanceDetailed>(playerName, teamCode, awayBench, p => { p.Location="Away"; p.Role="Bench"; }));
        }

        // Hepsini kaydet
        await _context.PlayerPerformancesByLocation.AddRangeAsync(listLocation);
        await _context.PlayerPerformancesByRole.AddRangeAsync(listRole);
        await _context.PlayerPerformancesDetailed.AddRangeAsync(listDetailed);
        await _context.SaveChangesAsync();

        return $"Oyuncu analizi tamamlandı. Toplam {listLocation.Count + listRole.Count + listDetailed.Count} satır veri işlendi.";
    }

    // --- GENERIC OYUNCU HESAPLAMA MOTORU ---
    private T Calc<T>(string name, string team, List<PlayerStatCurrent> games, Action<T> setExtraProps) where T : PlayerPerformanceBase, new()
    {
        int gp = games.Count;
        var p = new T
        {
            PlayerName = name,
            TeamCode = team,
            GamesPlayed = gp
        };

        // Ekstra özellikleri (Role, Location) ata
        setExtraProps(p);

        // Toplam Değişkenleri
        double sumMp=0, sumPts=0, sumFgm=0, sumFga=0, sumFg3m=0, sumFg3a=0, sumFtm=0, sumFta=0;
        double sumOrb=0, sumDrb=0, sumTrb=0, sumAst=0, sumStl=0, sumBlk=0, sumTov=0, sumPf=0, sumPm=0;
        
        // Advanced Stats Toplamları
        double sumTs=0, sumEfg=0, sumUsg=0, sumOrtg=0, sumDrtg=0, sumBpm=0;

        foreach (var g in games)
        {
            sumMp += ConvertMpToDouble(g.MP);
            sumPts += g.Pts;
            sumFgm += g.Fgm; sumFga += g.Fga;
            sumFg3m += g.Fg3m; sumFg3a += g.Fg3a;
            sumFtm += g.Ftm; sumFta += g.Fta;
            sumOrb += g.Orb; sumDrb += g.Drb; sumTrb += g.Trb;
            sumAst += g.Ast; sumStl += g.Stl; sumBlk += g.Blk;
            sumTov += g.Tov; sumPf += g.Pf; sumPm += g.PlusMinus;

            // Advanced
            sumTs += g.TsPct; sumEfg += g.EfgPct; sumUsg += g.UsgPct;
            sumOrtg += g.ORtg; sumDrtg += g.DRtg; sumBpm += g.Bpm;
        }

        // --- ORTALAMALARI HESAPLA ---
        p.MpAvg = Math.Round(sumMp/gp, 1);
        p.PtsAvg = Math.Round(sumPts/gp, 1);
        
        p.FgmAvg = Math.Round(sumFgm/gp, 1); p.FgaAvg = Math.Round(sumFga/gp, 1);
        p.FgPct = sumFga>0 ? Math.Round((sumFgm/sumFga)*100, 1) : 0;

        p.Fg3mAvg = Math.Round(sumFg3m/gp, 1); p.Fg3aAvg = Math.Round(sumFg3a/gp, 1);
        p.Fg3Pct = sumFg3a>0 ? Math.Round((sumFg3m/sumFg3a)*100, 1) : 0;

        // 2 Sayılık
        p.Fg2mAvg = Math.Round((sumFgm-sumFg3m)/gp, 1); 
        p.Fg2aAvg = Math.Round((sumFga-sumFg3a)/gp, 1);
        double fga2 = sumFga - sumFg3a;
        p.Fg2Pct = fga2>0 ? Math.Round(((sumFgm-sumFg3m)/fga2)*100, 1) : 0;

        p.FtmAvg = Math.Round(sumFtm/gp, 1); p.FtaAvg = Math.Round(sumFta/gp, 1);
        p.FtPct = sumFta>0 ? Math.Round((sumFtm/sumFta)*100, 1) : 0;

        p.OrbAvg = Math.Round(sumOrb/gp, 1); p.DrbAvg = Math.Round(sumDrb/gp, 1); p.TrbAvg = Math.Round(sumTrb/gp, 1);
        p.AstAvg = Math.Round(sumAst/gp, 1); p.StlAvg = Math.Round(sumStl/gp, 1); p.BlkAvg = Math.Round(sumBlk/gp, 1);
        p.TovAvg = Math.Round(sumTov/gp, 1); p.PfAvg = Math.Round(sumPf/gp, 1); 
        p.PlusMinusAvg = Math.Round(sumPm/gp, 1);

        // --- ADVANCED STATS ORTALAMALARI (Eğer PlayerPerformanceBase'de alanlar yoksa burası hata verir) ---
        // Not: BBR verileri %'leri 0.583 şeklinde verir. Biz 100 ile çarpmadan direkt ortalama alabiliriz veya x100 yapabiliriz.
        // Genelde BBR'de görünen: 58.3. Scraper'dan nasıl geldiğine bağlı. Biz direkt ortalama alalım.
        p.TsPctAvg = Math.Round(sumTs/gp, 3);
        p.EfgPctAvg = Math.Round(sumEfg/gp, 3);
        p.UsgPctAvg = Math.Round(sumUsg/gp, 1);
        p.ORtgAvg = Math.Round(sumOrtg/gp, 1);
        p.DRtgAvg = Math.Round(sumDrtg/gp, 1);
        p.BpmAvg = Math.Round(sumBpm/gp, 1);

        return p;
    }

    // --- YARDIMCI METODLAR ---
    private TeamPerformance CalculateTeamStats(string teamCode, string location, List<GameCurrent> games)
    {
        var p = new TeamPerformance
        {
            TeamCode = teamCode,
            Location = location,
            GamesPlayed = games.Count
        };

        double sumOwnPts = 0, sumOppPts = 0;
        double sumOwnFgm = 0, sumOwnFga = 0, sumOwnFg3m = 0, sumOwnFg3a = 0;
        double sumOwnFtm = 0, sumOwnFta = 0;
        double sumOwnAst = 0, sumOwnStl = 0, sumOwnBlk = 0, sumOwnTov = 0, sumOwnPf = 0;

        double sumOppFgm = 0, sumOppFga = 0, sumOppFg3m = 0, sumOppFg3a = 0;
        double sumOppFtm = 0, sumOppFta = 0;
        double sumOppAst = 0, sumOppStl = 0, sumOppBlk = 0, sumOppTov = 0, sumOppPf = 0;

        foreach (var game in games)
        {
            if (location == "Home")
            {
                sumOwnPts += game.HomeScore; sumOwnFgm += game.HomeFgm; sumOwnFga += game.HomeFga;
                sumOwnFg3m += game.HomeFg3m; sumOwnFg3a += game.HomeFg3a; sumOwnFtm += game.HomeFtm; sumOwnFta += game.HomeFta;
                sumOwnAst += game.HomeAst; sumOwnStl += game.HomeStl; sumOwnBlk += game.HomeBlk; sumOwnTov += game.HomeTov; sumOwnPf += game.HomePf;

                sumOppPts += game.AwayScore; sumOppFgm += game.AwayFgm; sumOppFga += game.AwayFga;
                sumOppFg3m += game.AwayFg3m; sumOppFg3a += game.AwayFg3a; sumOppFtm += game.AwayFtm; sumOppFta += game.AwayFta;
                sumOppAst += game.AwayAst; sumOppStl += game.AwayStl; sumOppBlk += game.AwayBlk; sumOppTov += game.AwayTov; sumOppPf += game.AwayPf;
            }
            else 
            {
                sumOwnPts += game.AwayScore; sumOwnFgm += game.AwayFgm; sumOwnFga += game.AwayFga;
                sumOwnFg3m += game.AwayFg3m; sumOwnFg3a += game.AwayFg3a; sumOwnFtm += game.AwayFtm; sumOwnFta += game.AwayFta;
                sumOwnAst += game.AwayAst; sumOwnStl += game.AwayStl; sumOwnBlk += game.AwayBlk; sumOwnTov += game.AwayTov; sumOwnPf += game.AwayPf;

                sumOppPts += game.HomeScore; sumOppFgm += game.HomeFgm; sumOppFga += game.HomeFga;
                sumOppFg3m += game.HomeFg3m; sumOppFg3a += game.HomeFg3a; sumOppFtm += game.HomeFtm; sumOppFta += game.HomeFta;
                sumOppAst += game.HomeAst; sumOppStl += game.HomeStl; sumOppBlk += game.HomeBlk; sumOppTov += game.HomeTov; sumOppPf += game.HomePf;
            }
        }

        int gp = games.Count;
        p.OwnPtsAvg = Math.Round(sumOwnPts / gp, 1);
        p.OwnFgmAvg = Math.Round(sumOwnFgm / gp, 1); p.OwnFgaAvg = Math.Round(sumOwnFga / gp, 1);
        p.OwnFgPct = sumOwnFga > 0 ? Math.Round((sumOwnFgm / sumOwnFga) * 100, 1) : 0;
        p.Own3PmAvg = Math.Round(sumOwnFg3m / gp, 1); p.Own3PaAvg = Math.Round(sumOwnFg3a / gp, 1);
        p.Own3PPct = sumOwnFg3a > 0 ? Math.Round((sumOwnFg3m / sumOwnFg3a) * 100, 1) : 0;
        p.Own2PmAvg = Math.Round((sumOwnFgm - sumOwnFg3m) / gp, 1); p.Own2PaAvg = Math.Round((sumOwnFga - sumOwnFg3a) / gp, 1);
        double own2PaTotal = sumOwnFga - sumOwnFg3a;
        p.Own2PPct = own2PaTotal > 0 ? Math.Round(((sumOwnFgm - sumOwnFg3m) / own2PaTotal) * 100, 1) : 0;
        p.OwnFtmAvg = Math.Round(sumOwnFtm / gp, 1); p.OwnFtaAvg = Math.Round(sumOwnFta / gp, 1);
        p.OwnFtPct = sumOwnFta > 0 ? Math.Round((sumOwnFtm / sumOwnFta) * 100, 1) : 0;
        p.OwnAstAvg = Math.Round(sumOwnAst / gp, 1); p.OwnStlAvg = Math.Round(sumOwnStl / gp, 1); p.OwnBlkAvg = Math.Round(sumOwnBlk / gp, 1);
        p.OwnTovAvg = Math.Round(sumOwnTov / gp, 1); p.OwnPfAvg = Math.Round(sumOwnPf / gp, 1);

        p.OppPtsAvg = Math.Round(sumOppPts / gp, 1);
        p.OppFgmAvg = Math.Round(sumOppFgm / gp, 1); p.OppFgaAvg = Math.Round(sumOppFga / gp, 1);
        p.OppFgPct = sumOppFga > 0 ? Math.Round((sumOppFgm / sumOppFga) * 100, 1) : 0;
        p.Opp3PmAvg = Math.Round(sumOppFg3m / gp, 1); p.Opp3PaAvg = Math.Round(sumOppFg3a / gp, 1);
        p.Opp3PPct = sumOppFg3a > 0 ? Math.Round((sumOppFg3m / sumOppFg3a) * 100, 1) : 0;
        p.Opp2PmAvg = Math.Round((sumOppFgm - sumOppFg3m) / gp, 1); p.Opp2PaAvg = Math.Round((sumOppFga - sumOppFg3a) / gp, 1);
        double opp2PaTotal = sumOppFga - sumOppFg3a;
        p.Opp2PPct = opp2PaTotal > 0 ? Math.Round(((sumOppFgm - sumOppFg3m) / opp2PaTotal) * 100, 1) : 0;
        p.OppFtmAvg = Math.Round(sumOppFtm / gp, 1); p.OppFtaAvg = Math.Round(sumOppFta / gp, 1);
        p.OppFtPct = sumOppFta > 0 ? Math.Round((sumOppFtm / sumOppFta) * 100, 1) : 0;
        p.OppAstAvg = Math.Round(sumOppAst / gp, 1); p.OppStlAvg = Math.Round(sumOppStl / gp, 1); p.OppBlkAvg = Math.Round(sumOppBlk / gp, 1);
        p.OppTovAvg = Math.Round(sumOppTov / gp, 1); p.OppPfAvg = Math.Round(sumOppPf / gp, 1);

        return p;
    }

    private double ConvertMpToDouble(string mpStr)
    {
        if (string.IsNullOrEmpty(mpStr)) return 0;
        var parts = mpStr.Split(':');
        if (parts.Length == 2)
        {
            if (double.TryParse(parts[0], out double min) && double.TryParse(parts[1], out double sec))
            {
                return min + (sec / 60.0);
            }
        }
        return 0;
    }
}