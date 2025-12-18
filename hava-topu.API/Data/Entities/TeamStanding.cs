using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

public class TeamStanding
{
    [Key]
    public int Id { get; set; }
    
    public DateTime ScrapeDate { get; set; } 
    public int Season { get; set; } 

    public string Conference { get; set; } = string.Empty;
    public int Rank { get; set; } 
    public string TeamName { get; set; } = string.Empty;
    public string TeamCode { get; set; } = string.Empty; 
    
    public int Wins { get; set; }
    public int Losses { get; set; }
    public double WinPct { get; set; } 
    public double GamesBehind { get; set; } 
    public double PointsPerGame { get; set; }
    public double OppPointsPerGame { get; set; }
    public string Streak { get; set; } = string.Empty; 
}