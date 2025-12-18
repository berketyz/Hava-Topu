using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

// Base class for team performance analysis
public abstract class TeamPerformanceBase
{
    [Key]
    public int Id { get; set; }
    public string TeamCode { get; set; } = string.Empty;
    public int GamesPlayed { get; set; }

    // Offensive statistics (Own team)
    public double OwnPtsAvg { get; set; }
    public double OwnFgmAvg { get; set; }
    public double OwnFgaAvg { get; set; }
    public double OwnFgPct { get; set; }
    public double Own3PmAvg { get; set; }
    public double Own3PaAvg { get; set; }
    public double Own3PPct { get; set; }
    public double Own2PmAvg { get; set; }
    public double Own2PaAvg { get; set; }
    public double Own2PPct { get; set; }
    public double OwnFtmAvg { get; set; }
    public double OwnFtaAvg { get; set; }
    public double OwnFtPct { get; set; }
    public double OwnAstAvg { get; set; }
    public double OwnStlAvg { get; set; }
    public double OwnBlkAvg { get; set; }
    public double OwnTovAvg { get; set; }
    public double OwnPfAvg { get; set; }

    // Defensive statistics (Opponent)
    public double OppPtsAvg { get; set; }
    public double OppFgmAvg { get; set; }
    public double OppFgaAvg { get; set; }
    public double OppFgPct { get; set; }
    public double Opp3PmAvg { get; set; }
    public double Opp3PaAvg { get; set; }
    public double Opp3PPct { get; set; }
    public double Opp2PmAvg { get; set; }
    public double Opp2PaAvg { get; set; }
    public double Opp2PPct { get; set; }
    public double OppFtmAvg { get; set; }
    public double OppFtaAvg { get; set; }
    public double OppFtPct { get; set; }
    public double OppAstAvg { get; set; }
    public double OppStlAvg { get; set; }
    public double OppBlkAvg { get; set; }
    public double OppTovAvg { get; set; }
    public double OppPfAvg { get; set; }
}

// Performance by location (Home/Away)
public class TeamPerformance : TeamPerformanceBase
{
    public string Location { get; set; } = string.Empty; // Home or Away
}

// Overall season performance
public class TeamPerformanceOverall : TeamPerformanceBase
{
}

// Last 5 games performance
public class TeamPerformanceLast5 : TeamPerformanceBase
{
}

