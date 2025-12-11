using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

public class TeamStanding
{
    [Key]
    public int Id { get; set; }
    
    public DateTime ScrapeDate { get; set; } // Ne zaman çektik?
    public int Season { get; set; } // 2025

    public string Conference { get; set; } // East / West
    public int Rank { get; set; } // Sıralama (1, 2, 3...)
    public string TeamName { get; set; } // Boston Celtics
    public string TeamCode { get; set; } // BOS (Eşleştirme için önemli)
    
    public int Wins { get; set; }
    public int Losses { get; set; }
    public double WinPct { get; set; } // .750
    public double GamesBehind { get; set; } // Liderle fark
    public double PointsPerGame { get; set; }
    public double OppPointsPerGame { get; set; }
    public string Streak { get; set; } = string.Empty; // W 2, L 1
}