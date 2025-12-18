using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hava_topu.API.Data.Entities;

// Base class for NBA game/match data
public abstract class NbaMatchBase
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public string Id { get; set; } = string.Empty;

    public DateTime GameDate { get; set; }
    public string Season { get; set; } = string.Empty;
    public string GameType { get; set; } = string.Empty;

    public int Attendance { get; set; } 
    public int OvertimeCount { get; set; } 
    public string Duration { get; set; } = "0:00"; 

    public string HomeTeamCode { get; set; } = string.Empty;
    public string AwayTeamCode { get; set; } = string.Empty;

    public int HomeScore { get; set; }
    public int AwayScore { get; set; }

    // Quarter scores
    public int HomeQ1 { get; set; }
    public int HomeQ2 { get; set; }
    public int HomeQ3 { get; set; }
    public int HomeQ4 { get; set; }
    public int HomeOT { get; set; } 

    public int AwayQ1 { get; set; }
    public int AwayQ2 { get; set; }
    public int AwayQ3 { get; set; }
    public int AwayQ4 { get; set; }
    public int AwayOT { get; set; }

    // Four Factors (Home Team)
    public double HomePace { get; set; }
    public double HomeEfG { get; set; }
    public double HomeTovPct { get; set; }
    public double HomeOrbPct { get; set; }
    public double HomeFtRate { get; set; }
    public double HomeOffRtg { get; set; }

    // Four Factors (Away Team)
    public double AwayPace { get; set; }
    public double AwayEfG { get; set; }
    public double AwayTovPct { get; set; }
    public double AwayOrbPct { get; set; }
    public double AwayFtRate { get; set; }
    public double AwayOffRtg { get; set; }

    // Team statistics (Home)
    public int HomeFgm { get; set; } 
    public int HomeFga { get; set; } 
    public int HomeFg3m { get; set; } 
    public int HomeFg3a { get; set; } 
    public int HomeFtm { get; set; }  
    public int HomeFta { get; set; }  
    public int HomeReb { get; set; }  
    public int HomeAst { get; set; }  
    public int HomeStl { get; set; }  
    public int HomeBlk { get; set; }  
    public int HomeTov { get; set; }  
    public int HomePf { get; set; }   

    // Team statistics (Away)
    public int AwayFgm { get; set; }
    public int AwayFga { get; set; }
    public int AwayFg3m { get; set; }
    public int AwayFg3a { get; set; }
    public int AwayFtm { get; set; }
    public int AwayFta { get; set; }
    public int AwayReb { get; set; }
    public int AwayAst { get; set; }
    public int AwayStl { get; set; }
    public int AwayBlk { get; set; }
    public int AwayTov { get; set; }
    public int AwayPf { get; set; }
}

// Current season game data
public class GameCurrent : NbaMatchBase { }

