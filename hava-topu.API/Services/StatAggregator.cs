using hava_topu.API.Data.Entities;

namespace hava_topu.API.Services;

public class StatAggregator
{
    // Accumulators
    public double SumMp { get; private set; }
    public double SumPts { get; private set; }
    public double SumFgm { get; private set; }
    public double SumFga { get; private set; }
    public double SumFg3m { get; private set; }
    public double SumFg3a { get; private set; }
    public double SumFtm { get; private set; }
    public double SumFta { get; private set; }
    public double SumOrb { get; private set; }
    public double SumDrb { get; private set; }
    public double SumTrb { get; private set; }
    public double SumAst { get; private set; }
    public double SumStl { get; private set; }
    public double SumBlk { get; private set; }
    public double SumTov { get; private set; }
    public double SumPf { get; private set; }
    public double SumPlusMinus { get; private set; }
    public double SumTs { get; private set; }
    public double SumEfg { get; private set; }
    public double SumUsg { get; private set; }
    public double SumOrtg { get; private set; }
    public double SumDrtg { get; private set; }
    public double SumBpm { get; private set; }
    
    public int Count { get; private set; }

    public void Add(PlayerStatCurrent g)
    {
        SumMp += ConvertMpToDouble(g.MP);
        SumPts += g.Pts;
        SumFgm += g.Fgm;
        SumFga += g.Fga;
        SumFg3m += g.Fg3m;
        SumFg3a += g.Fg3a;
        SumFtm += g.Ftm;
        SumFta += g.Fta;
        SumOrb += g.Orb;
        SumDrb += g.Drb;
        SumTrb += g.Trb;
        SumAst += g.Ast;
        SumStl += g.Stl;
        SumBlk += g.Blk;
        SumTov += g.Tov;
        SumPf += g.Pf;
        SumPlusMinus += g.PlusMinus;
        SumTs += g.TsPct;
        SumEfg += g.EfgPct;
        SumUsg += g.UsgPct;
        SumOrtg += g.ORtg;
        SumDrtg += g.DRtg;
        SumBpm += g.Bpm;

        Count++;
    }

    private static double ConvertMpToDouble(string mpStr)
    {
        if (string.IsNullOrEmpty(mpStr)) return 0;
        var parts = mpStr.Split(':');
        return parts.Length == 2 && double.TryParse(parts[0], out double m) && double.TryParse(parts[1], out double s) ? m + (s / 60.0) : 0;
    }

    public T CalculateAverages<T>(string name, string team) where T : PlayerPerformanceBase, new()
    {
        var p = new T { PlayerName = name, TeamCode = team, GamesPlayed = Count };
        if (Count == 0) return p;

        p.MpAvg = Math.Round(SumMp / Count, 1);
        p.PtsAvg = Math.Round(SumPts / Count, 1);
        p.FgmAvg = Math.Round(SumFgm / Count, 1);
        p.FgaAvg = Math.Round(SumFga / Count, 1);
        p.FgPct = SumFga > 0 ? Math.Round((SumFgm / SumFga) * 100, 1) : 0;
        p.Fg3mAvg = Math.Round(SumFg3m / Count, 1);
        p.Fg3aAvg = Math.Round(SumFg3a / Count, 1);
        p.Fg3Pct = SumFg3a > 0 ? Math.Round((SumFg3m / SumFg3a) * 100, 1) : 0;
        
        p.Fg2mAvg = Math.Round((SumFgm - SumFg3m) / Count, 1);
        p.Fg2aAvg = Math.Round((SumFga - SumFg3a) / Count, 1);
        double fga2 = SumFga - SumFg3a;
        p.Fg2Pct = fga2 > 0 ? Math.Round(((SumFgm - SumFg3m) / fga2) * 100, 1) : 0;

        p.FtmAvg = Math.Round(SumFtm / Count, 1);
        p.FtaAvg = Math.Round(SumFta / Count, 1);
        p.FtPct = SumFta > 0 ? Math.Round((SumFtm / SumFta) * 100, 1) : 0;

        p.OrbAvg = Math.Round(SumOrb / Count, 1);
        p.DrbAvg = Math.Round(SumDrb / Count, 1);
        p.TrbAvg = Math.Round(SumTrb / Count, 1);
        p.AstAvg = Math.Round(SumAst / Count, 1);
        p.StlAvg = Math.Round(SumStl / Count, 1);
        p.BlkAvg = Math.Round(SumBlk / Count, 1);
        p.TovAvg = Math.Round(SumTov / Count, 1);
        p.PfAvg = Math.Round(SumPf / Count, 1);
        p.PlusMinusAvg = Math.Round(SumPlusMinus / Count, 1);

        p.TsPctAvg = Math.Round(SumTs / Count, 3);
        p.EfgPctAvg = Math.Round(SumEfg / Count, 3);
        p.UsgPctAvg = Math.Round(SumUsg / Count, 1);
        p.ORtgAvg = Math.Round(SumOrtg / Count, 1);
        p.DRtgAvg = Math.Round(SumDrtg / Count, 1);
        p.BpmAvg = Math.Round(SumBpm / Count, 1);

        return p;
    }
}
