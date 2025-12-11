using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

public class PlayerSeasonStat
{
    [Key]
    public int Id { get; set; }

    public int Season { get; set; } 
    
    // DEĞİŞİKLİK 1: Artık Null olabilir (Henüz eşleşmemişse)
    public int? PlayerId { get; set; } 

    // DEĞİŞİKLİK 2: Eşleştirme yapmak için BBR ID'sini burada da tutmalıyız
    public string BbrId { get; set; } = string.Empty;

    public string PlayerName { get; set; } 
    
    // ... (Geri kalan tüm istatistik sütunları aynı kalsın) ...
    public string Age { get; set; }
    public string Team { get; set; } 
    public string Pos { get; set; }
    public int G { get; set; }  
    public int GS { get; set; } 
    public double MP { get; set; } 
    public double Fgm { get; set; }
    public double Fga { get; set; }
    public double FgPct { get; set; }
    public double Fg3m { get; set; }
    public double Fg3a { get; set; }
    public double Fg3Pct { get; set; }
    public double Fg2m { get; set; }
    public double Fg2a { get; set; }
    public double Fg2Pct { get; set; }
    public double EfgPct { get; set; }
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