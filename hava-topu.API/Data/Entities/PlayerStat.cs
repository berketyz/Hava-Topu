using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

// Base class for player statistics
public abstract class PlayerStatsBase
{
    [Key]
    public int Id { get; set; } 
    public string GameId { get; set; } = string.Empty;
    public string TeamCode { get; set; } = string.Empty;
    public string PlayerName { get; set; } = string.Empty;
    public int PlayerId { get; set; }
    public string MP { get; set; } = string.Empty; // Minutes played
    public bool IsStarter { get; set; }

    // Basic statistics
    public int Fgm { get; set; }
    public int Fga { get; set; }
    public int Fg3m { get; set; }
    public int Fg3a { get; set; }
    public int Ftm { get; set; }
    public int Fta { get; set; }
    public int Orb { get; set; }
    public int Drb { get; set; }
    public int Trb { get; set; } 
    public int Ast { get; set; }
    public int Stl { get; set; }
    public int Blk { get; set; }
    public int Tov { get; set; }
    public int Pf { get; set; }
    public int Pts { get; set; } 
    public int PlusMinus { get; set; }

    // Advanced statistics
    public double TsPct { get; set; }  // True Shooting %
    public double EfgPct { get; set; } // Effective FG %
    public double ThreePar { get; set; } // 3P Attempt Rate
    public double Ftr { get; set; }    // Free Throw Rate
    public double OrbPct { get; set; } // Off Reb %
    public double DrbPct { get; set; } // Def Reb %
    public double TrbPct { get; set; } // Total Reb %
    public double AstPct { get; set; }
    public double StlPct { get; set; }
    public double BlkPct { get; set; }
    public double TovPct { get; set; }
    public double UsgPct { get; set; } // Usage %
    public double ORtg { get; set; }   // Offensive Rating
    public double DRtg { get; set; }   // Defensive Rating
    public double Bpm { get; set; }    // Box Plus/Minus
}

// Current season player statistics
public class PlayerStatCurrent : PlayerStatsBase { }

// Quarterly player statistics
public class PlayerStatQuarterly
{
    [Key]
    public int Id { get; set; }
    public string GameId { get; set; } = string.Empty;
    public string PlayerName { get; set; } = string.Empty;
    public string TeamCode { get; set; } = string.Empty;
    public string Quarter { get; set; } = string.Empty; // Q1, Q2, Q3, Q4, OT1...
    
    // Basic statistics per quarter
    public int Pts { get; set; }
    public int Reb { get; set; }
    public int Ast { get; set; }
    public int Fgm { get; set; }
    public int Fga { get; set; }
}

