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

    // =========================================================================
    // 1. TAKIM ANALİZİ
    // =========================================================================
    public async Task<string> CalculateTeamPerformancesAsync()
    {

        _context.TeamPerformances.RemoveRange(_context.TeamPerformances);
        _context.TeamPerformancesOverall.RemoveRange(_context.TeamPerformancesOverall);
        _context.TeamPerformancesLast5.RemoveRange(_context.TeamPerformancesLast5);
        await _context.SaveChangesAsync();

        var games = await _context.GamesCurrent.AsNoTracking().ToListAsync();
        if (!games.Any()) return "Hesaplanacak takım verisi bulunamadı.";

        var listSplit = new List<TeamPerformance>();
        var listOverall = new List<TeamPerformanceOverall>();
        var listLast5 = new List<TeamPerformanceLast5>();

        var allTeams = games.Select(g => g.HomeTeamCode).Union(games.Select(g => g.AwayTeamCode)).Distinct().ToList();

        foreach (var team in allTeams)
        {
            // 1. Home / Away Split
            var homeGames = games.Where(g => g.HomeTeamCode == team).ToList();
            var awayGames = games.Where(g => g.AwayTeamCode == team).ToList();
            
            if (homeGames.Any()) listSplit.Add(CalcTeam<TeamPerformance>(team, homeGames, t => t.Location = "Home"));
            if (awayGames.Any()) listSplit.Add(CalcTeam<TeamPerformance>(team, awayGames, t => t.Location = "Away"));

            // 2. Overall (Tüm Maçlar)
            var allTeamGames = games.Where(g => g.HomeTeamCode == team || g.AwayTeamCode == team).ToList();
            if (allTeamGames.Any())
            {
                listOverall.Add(CalcTeam<TeamPerformanceOverall>(team, allTeamGames, null));
            }

            // 3. Last 5 Games (En son oynanan 5 maç)

            var last5Games = allTeamGames.OrderByDescending(g => g.GameDate).Take(5).ToList();
            if (last5Games.Any())
            {
                listLast5.Add(CalcTeam<TeamPerformanceLast5>(team, last5Games, null));
            }
        }

        await _context.TeamPerformances.AddRangeAsync(listSplit);
        await _context.TeamPerformancesOverall.AddRangeAsync(listOverall);
        await _context.TeamPerformancesLast5.AddRangeAsync(listLast5);
        await _context.SaveChangesAsync();

        return $"Takım analizi: Split({listSplit.Count}), Overall({listOverall.Count}), Last5({listLast5.Count})";
    }

    // =========================================================================
    // 2. OYUNCU ANALİZİ (DÜZELTİLDİ: Detailed Tablosu Eklendi)
    // =========================================================================
    public async Task<string> CalculatePlayerPerformancesAsync()
    {

        // Last 5 için tarih eşleşmesi
        var gameDates = await _context.GamesCurrent.ToDictionaryAsync(g => g.Id, g => g.GameDate);
        var stats = await _context.PlayerStatsCurrent.AsNoTracking().ToListAsync();

        if (!stats.Any()) return "Hesaplanacak oyuncu verisi bulunamadı.";

        using var transaction = await _context.Database.BeginTransactionAsync();
        try 
        {
            _context.PlayerPerformancesByLocation.RemoveRange(_context.PlayerPerformancesByLocation);
            _context.PlayerPerformancesByRole.RemoveRange(_context.PlayerPerformancesByRole);
            _context.PlayerPerformancesDetailed.RemoveRange(_context.PlayerPerformancesDetailed);
            _context.PlayerPerformancesOverall.RemoveRange(_context.PlayerPerformancesOverall);
            _context.PlayerPerformancesLast5.RemoveRange(_context.PlayerPerformancesLast5);
            await _context.SaveChangesAsync();

            // Listeler
            var listLocation = new List<PlayerPerformanceLocation>();
            var listRole = new List<PlayerPerformanceStarter>();
            var listDetailed = new List<PlayerPerformanceDetailed>();
            var listOverall = new List<PlayerPerformanceOverall>();
            var listLast5 = new List<PlayerPerformanceLast5>();

            var playerGroups = stats.GroupBy(x => new { x.PlayerName, x.TeamCode }).ToList();

            foreach (var group in playerGroups)
            {
                string name = group.Key.PlayerName;
                string team = group.Key.TeamCode;
                var allGames = group.ToList();

                // 1. LOCATION (Home / Away)
                var homeGames = allGames.Where(x => x.GameId.EndsWith(team)).ToList();
                var awayGames = allGames.Where(x => !x.GameId.EndsWith(team)).ToList();
                if (homeGames.Any()) listLocation.Add(CalcPlayer<PlayerPerformanceLocation>(name, team, homeGames, p => p.Location = "Home"));
                if (awayGames.Any()) listLocation.Add(CalcPlayer<PlayerPerformanceLocation>(name, team, awayGames, p => p.Location = "Away"));

                // 2. ROLE (Starter / Bench)
                var starterGames = allGames.Where(x => x.IsStarter).ToList();
                var benchGames = allGames.Where(x => !x.IsStarter).ToList();
                if (starterGames.Any()) listRole.Add(CalcPlayer<PlayerPerformanceStarter>(name, team, starterGames, p => p.Role = "Starter"));
                if (benchGames.Any()) listRole.Add(CalcPlayer<PlayerPerformanceStarter>(name, team, benchGames, p => p.Role = "Bench"));

                // 3. DETAILED (Home-Starter, Home-Bench, Away-Starter, Away-Bench)
                var homeStart = homeGames.Where(x => x.IsStarter).ToList();
                var homeBench = homeGames.Where(x => !x.IsStarter).ToList();
                var awayStart = awayGames.Where(x => x.IsStarter).ToList();
                var awayBench = awayGames.Where(x => !x.IsStarter).ToList();

                if (homeStart.Any()) listDetailed.Add(CalcPlayer<PlayerPerformanceDetailed>(name, team, homeStart, p => { p.Location="Home"; p.Role="Starter"; }));
                if (homeBench.Any()) listDetailed.Add(CalcPlayer<PlayerPerformanceDetailed>(name, team, homeBench, p => { p.Location="Home"; p.Role="Bench"; }));
                if (awayStart.Any()) listDetailed.Add(CalcPlayer<PlayerPerformanceDetailed>(name, team, awayStart, p => { p.Location="Away"; p.Role="Starter"; }));
                if (awayBench.Any()) listDetailed.Add(CalcPlayer<PlayerPerformanceDetailed>(name, team, awayBench, p => { p.Location="Away"; p.Role="Bench"; }));

                // 4. OVERALL (Tüm Sezon)
                listOverall.Add(CalcPlayer<PlayerPerformanceOverall>(name, team, allGames, null));

                // 5. LAST 5 GAMES
                var last5 = allGames
                    .Select(p => new { Stat = p, Date = gameDates.ContainsKey(p.GameId) ? gameDates[p.GameId] : DateTime.MinValue })
                    .OrderByDescending(x => x.Date)
                    .Take(5)
                    .Select(x => x.Stat)
                    .ToList();

                if (last5.Any()) listLast5.Add(CalcPlayer<PlayerPerformanceLast5>(name, team, last5, null));
            }

            // Toplu Kayıt
            await _context.PlayerPerformancesByLocation.AddRangeAsync(listLocation);
            await _context.PlayerPerformancesByRole.AddRangeAsync(listRole);
            await _context.PlayerPerformancesDetailed.AddRangeAsync(listDetailed);
            await _context.PlayerPerformancesOverall.AddRangeAsync(listOverall);
            await _context.PlayerPerformancesLast5.AddRangeAsync(listLast5);
            
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return $"Oyuncu analizi tamamlandı. Detailed({listDetailed.Count}) satır dahil tüm veriler güncellendi.";
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            throw new Exception($"CalculatePlayerPerformancesAsync hatası: {ex.Message}", ex);
        }
    }



    private T CalcPlayer<T>(string name, string team, List<PlayerStatCurrent> games, Action<T>? setExtraProps) where T : PlayerPerformanceBase, new()
    {
        int gp = games.Count;
        var p = new T { PlayerName = name, TeamCode = team, GamesPlayed = gp };
        if (setExtraProps != null) setExtraProps(p);

        double sumMp=0, sumPts=0, sumFgm=0, sumFga=0, sumFg3m=0, sumFg3a=0, sumFtm=0, sumFta=0;
        double sumOrb=0, sumDrb=0, sumTrb=0, sumAst=0, sumStl=0, sumBlk=0, sumTov=0, sumPf=0, sumPm=0;
        double sumTs=0, sumEfg=0, sumUsg=0, sumOrtg=0, sumDrtg=0, sumBpm=0;

        foreach (var g in games)
        {
            sumMp += ConvertMpToDouble(g.MP); sumPts += g.Pts;
            sumFgm += g.Fgm; sumFga += g.Fga; sumFg3m += g.Fg3m; sumFg3a += g.Fg3a;
            sumFtm += g.Ftm; sumFta += g.Fta; sumOrb += g.Orb; sumDrb += g.Drb; sumTrb += g.Trb;
            sumAst += g.Ast; sumStl += g.Stl; sumBlk += g.Blk; sumTov += g.Tov; sumPf += g.Pf; sumPm += g.PlusMinus;
            sumTs += g.TsPct; sumEfg += g.EfgPct; sumUsg += g.UsgPct; sumOrtg += g.ORtg; sumDrtg += g.DRtg; sumBpm += g.Bpm;
        }

        p.MpAvg = Math.Round(sumMp/gp, 1); p.PtsAvg = Math.Round(sumPts/gp, 1);
        p.FgmAvg = Math.Round(sumFgm/gp, 1); p.FgaAvg = Math.Round(sumFga/gp, 1); p.FgPct = sumFga>0 ? Math.Round((sumFgm/sumFga)*100, 1) : 0;
        p.Fg3mAvg = Math.Round(sumFg3m/gp, 1); p.Fg3aAvg = Math.Round(sumFg3a/gp, 1); p.Fg3Pct = sumFg3a>0 ? Math.Round((sumFg3m/sumFg3a)*100, 1) : 0;
        p.Fg2mAvg = Math.Round((sumFgm-sumFg3m)/gp, 1); p.Fg2aAvg = Math.Round((sumFga-sumFg3a)/gp, 1);
        double fga2 = sumFga - sumFg3a; p.Fg2Pct = fga2>0 ? Math.Round(((sumFgm-sumFg3m)/fga2)*100, 1) : 0;
        p.FtmAvg = Math.Round(sumFtm/gp, 1); p.FtaAvg = Math.Round(sumFta/gp, 1); p.FtPct = sumFta>0 ? Math.Round((sumFtm/sumFta)*100, 1) : 0;
        p.OrbAvg = Math.Round(sumOrb/gp, 1); p.DrbAvg = Math.Round(sumDrb/gp, 1); p.TrbAvg = Math.Round(sumTrb/gp, 1);
        p.AstAvg = Math.Round(sumAst/gp, 1); p.StlAvg = Math.Round(sumStl/gp, 1); p.BlkAvg = Math.Round(sumBlk/gp, 1);
        p.TovAvg = Math.Round(sumTov/gp, 1); p.PfAvg = Math.Round(sumPf/gp, 1); p.PlusMinusAvg = Math.Round(sumPm/gp, 1);
        
        p.TsPctAvg = Math.Round(sumTs/gp, 3); p.EfgPctAvg = Math.Round(sumEfg/gp, 3); p.UsgPctAvg = Math.Round(sumUsg/gp, 1);
        p.ORtgAvg = Math.Round(sumOrtg/gp, 1); p.DRtgAvg = Math.Round(sumDrtg/gp, 1); p.BpmAvg = Math.Round(sumBpm/gp, 1);

        return p;
    }

    private T CalcTeam<T>(string teamCode, List<GameCurrent> games, Action<T>? setExtraProps) where T : TeamPerformanceBase, new()
    {
        var p = new T { TeamCode = teamCode, GamesPlayed = games.Count };
        if (setExtraProps != null) setExtraProps(p);

        double sOwnPts=0, sOwnFgm=0, sOwnFga=0, sOwnFg3m=0, sOwnFg3a=0, sOwnFtm=0, sOwnFta=0, sOwnAst=0, sOwnStl=0, sOwnBlk=0, sOwnTov=0, sOwnPf=0;
        double sOppPts=0, sOppFgm=0, sOppFga=0, sOppFg3m=0, sOppFg3a=0, sOppFtm=0, sOppFta=0, sOppAst=0, sOppStl=0, sOppBlk=0, sOppTov=0, sOppPf=0;

        foreach (var g in games)
        {
            bool isHome = g.HomeTeamCode == teamCode;
            if (isHome) {
                sOwnPts+=g.HomeScore; sOwnFgm+=g.HomeFgm; sOwnFga+=g.HomeFga; sOwnFg3m+=g.HomeFg3m; sOwnFg3a+=g.HomeFg3a; sOwnFtm+=g.HomeFtm; sOwnFta+=g.HomeFta; sOwnAst+=g.HomeAst; sOwnStl+=g.HomeStl; sOwnBlk+=g.HomeBlk; sOwnTov+=g.HomeTov; sOwnPf+=g.HomePf;
                sOppPts+=g.AwayScore; sOppFgm+=g.AwayFgm; sOppFga+=g.AwayFga; sOppFg3m+=g.AwayFg3m; sOppFg3a+=g.AwayFg3a; sOppFtm+=g.AwayFtm; sOppFta+=g.AwayFta; sOppAst+=g.AwayAst; sOppStl+=g.AwayStl; sOppBlk+=g.AwayBlk; sOppTov+=g.AwayTov; sOppPf+=g.AwayPf;
            } else {
                sOwnPts+=g.AwayScore; sOwnFgm+=g.AwayFgm; sOwnFga+=g.AwayFga; sOwnFg3m+=g.AwayFg3m; sOwnFg3a+=g.AwayFg3a; sOwnFtm+=g.AwayFtm; sOwnFta+=g.AwayFta; sOwnAst+=g.AwayAst; sOwnStl+=g.AwayStl; sOwnBlk+=g.AwayBlk; sOwnTov+=g.AwayTov; sOwnPf+=g.AwayPf;
                sOppPts+=g.HomeScore; sOppFgm+=g.HomeFgm; sOppFga+=g.HomeFga; sOppFg3m+=g.HomeFg3m; sOppFg3a+=g.HomeFg3a; sOppFtm+=g.HomeFtm; sOppFta+=g.HomeFta; sOppAst+=g.HomeAst; sOppStl+=g.HomeStl; sOppBlk+=g.HomeBlk; sOppTov+=g.HomeTov; sOppPf+=g.HomePf;
            }
        }

        int gp = games.Count;
        p.OwnPtsAvg=Math.Round(sOwnPts/gp,1); p.OwnFgmAvg=Math.Round(sOwnFgm/gp,1); p.OwnFgaAvg=Math.Round(sOwnFga/gp,1); p.OwnFgPct=sOwnFga>0?Math.Round((sOwnFgm/sOwnFga)*100,1):0;
        p.Own3PmAvg=Math.Round(sOwnFg3m/gp,1); p.Own3PaAvg=Math.Round(sOwnFg3a/gp,1); p.Own3PPct=sOwnFg3a>0?Math.Round((sOwnFg3m/sOwnFg3a)*100,1):0;
        p.Own2PmAvg=Math.Round((sOwnFgm-sOwnFg3m)/gp,1); p.Own2PaAvg=Math.Round((sOwnFga-sOwnFg3a)/gp,1); p.Own2PPct=(sOwnFga-sOwnFg3a)>0?Math.Round(((sOwnFgm-sOwnFg3m)/(sOwnFga-sOwnFg3a))*100,1):0;
        p.OwnFtmAvg=Math.Round(sOwnFtm/gp,1); p.OwnFtaAvg=Math.Round(sOwnFta/gp,1); p.OwnFtPct=sOwnFta>0?Math.Round((sOwnFtm/sOwnFta)*100,1):0;
        p.OwnAstAvg=Math.Round(sOwnAst/gp,1); p.OwnStlAvg=Math.Round(sOwnStl/gp,1); p.OwnBlkAvg=Math.Round(sOwnBlk/gp,1); p.OwnTovAvg=Math.Round(sOwnTov/gp,1); p.OwnPfAvg=Math.Round(sOwnPf/gp,1);

        p.OppPtsAvg=Math.Round(sOppPts/gp,1); p.OppFgmAvg=Math.Round(sOppFgm/gp,1); p.OppFgaAvg=Math.Round(sOppFga/gp,1); p.OppFgPct=sOppFga>0?Math.Round((sOppFgm/sOppFga)*100,1):0;
        p.Opp3PmAvg=Math.Round(sOppFg3m/gp,1); p.Opp3PaAvg=Math.Round(sOppFg3a/gp,1); p.Opp3PPct=sOppFg3a>0?Math.Round((sOppFg3m/sOppFg3a)*100,1):0;
        p.Opp2PmAvg=Math.Round((sOppFgm-sOppFg3m)/gp,1); p.Opp2PaAvg=Math.Round((sOppFga-sOppFg3a)/gp,1); p.Opp2PPct=(sOppFga-sOppFg3a)>0?Math.Round(((sOppFgm-sOppFg3m)/(sOppFga-sOppFg3a))*100,1):0;
        p.OppFtmAvg=Math.Round(sOppFtm/gp,1); p.OppFtaAvg=Math.Round(sOppFta/gp,1); p.OppFtPct=sOppFta>0?Math.Round((sOppFtm/sOppFta)*100,1):0;
        p.OppAstAvg=Math.Round(sOppAst/gp,1); p.OppStlAvg=Math.Round(sOppStl/gp,1); p.OppBlkAvg=Math.Round(sOppBlk/gp,1); p.OppTovAvg=Math.Round(sOppTov/gp,1); p.OppPfAvg=Math.Round(sOppPf/gp,1);

        return p;
    }

    private double ConvertMpToDouble(string mpStr)
    {
        if (string.IsNullOrEmpty(mpStr)) return 0;
        var parts = mpStr.Split(':');
        return parts.Length == 2 && double.TryParse(parts[0], out double m) && double.TryParse(parts[1], out double s) ? m + (s/60.0) : 0;
    }
}