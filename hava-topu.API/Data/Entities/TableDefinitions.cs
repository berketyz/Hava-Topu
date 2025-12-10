namespace hava_topu.API.Data.Entities;

public class GameCurrent : NbaMatchBase { }
public class PlayerStatCurrent : PlayerStatsBase { }

// YENİ: Çeyrek Bazlı Oyuncu İstatistiği Tablosu
public class PlayerStatQuarterly
{
    public int Id { get; set; }
    public string GameId { get; set; }
    public string PlayerName { get; set; }
    public string TeamCode { get; set; }
    public string Quarter { get; set; } // Q1, Q2, Q3, Q4, OT1...
    
    // Temel istatistikler
    public int Pts { get; set; }
    public int Reb { get; set; }
    public int Ast { get; set; }
    public int Fgm { get; set; }
    public int Fga { get; set; }
    // ... İhtiyaç duydukça artırılabilir
}