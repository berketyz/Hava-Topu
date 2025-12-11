using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

public class TeamSeasonStat
{
    [Key]
    public int Id { get; set; }
    
    public int Season { get; set; } // Örn: 2024 (2023-2024 Sezonu)
    public string TeamCode { get; set; } // BOS, LAL

    // İstenilen İstatistikler
    public double Fgm { get; set; }
    public double Fga { get; set; }
    public double FgPct { get; set; }
    public double Fg3m { get; set; }
    public double Fg3a { get; set; }
    public double Fg3Pct { get; set; }
    public double Fg2m { get; set; }
    public double Fg2a { get; set; }
    public double Fg2Pct { get; set; }
    public double Ftm { get; set; }
    public double Fta { get; set; }
    public double FtPct { get; set; }
    public double Orb { get; set; }
    public double Drb { get; set; }
    public double Trb { get; set; }
    public double Ast { get; set; }
    public double Stl { get; set; }
    public double Blk { get; set; }
    public double Tov { get; set; }
    public double Pf { get; set; }
    public double Pts { get; set; }
}