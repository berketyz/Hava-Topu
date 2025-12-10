using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

public abstract class PlayerPerformanceBase
{
    [Key]
    public int Id { get; set; }
    public string PlayerName { get; set; }
    public string TeamCode { get; set; }
    public int GamesPlayed { get; set; }

    // --- ORTAK İSTATİSTİKLER ---
    public double MpAvg { get; set; }
    public double PtsAvg { get; set; }
    public double FgmAvg { get; set; }
    public double FgaAvg { get; set; }
    public double FgPct { get; set; }
    public double Fg3mAvg { get; set; }
    public double Fg3aAvg { get; set; }
    public double Fg3Pct { get; set; }
    public double Fg2mAvg { get; set; }
    public double Fg2aAvg { get; set; }
    public double Fg2Pct { get; set; }
    public double FtmAvg { get; set; }
    public double FtaAvg { get; set; }
    public double FtPct { get; set; }
    public double OrbAvg { get; set; }
    public double DrbAvg { get; set; }
    public double TrbAvg { get; set; }
    public double AstAvg { get; set; }
    public double StlAvg { get; set; }
    public double BlkAvg { get; set; }
    public double TovAvg { get; set; }
    public double PfAvg { get; set; }
    public double PlusMinusAvg { get; set; }

    // --- YENİ EKLENEN ADVANCED STATS ORTALAMALARI ---
    // (Veritabanında eksik olanlar bunlar)
    public double TsPctAvg { get; set; }
    public double EfgPctAvg { get; set; }
    public double UsgPctAvg { get; set; }
    public double ORtgAvg { get; set; }
    public double DRtgAvg { get; set; }
    public double BpmAvg { get; set; }
}