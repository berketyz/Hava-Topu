using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

public class TeamPerformance
{
    [Key]
    public int Id { get; set; }

    public string TeamCode { get; set; } // LAL, BOS vb.
    public string Location { get; set; } // "Home" veya "Away"
    public int GamesPlayed { get; set; } // Kaç maç üzerinden hesaplandı?

    // --- HÜCUM (KENDİ ATTIKLARI) ---
    public double OwnPtsAvg { get; set; } // Ortalama Sayı

    // Genel Şut
    public double OwnFgmAvg { get; set; }
    public double OwnFgaAvg { get; set; }
    public double OwnFgPct { get; set; } // Yüzde

    // 3 Sayı
    public double Own3PmAvg { get; set; }
    public double Own3PaAvg { get; set; }
    public double Own3PPct { get; set; }

    // 2 Sayı (Türetilmiş Veri)
    public double Own2PmAvg { get; set; }
    public double Own2PaAvg { get; set; }
    public double Own2PPct { get; set; }

    // Serbest Atış
    public double OwnFtmAvg { get; set; }
    public double OwnFtaAvg { get; set; }
    public double OwnFtPct { get; set; }

    // Diğerleri
    public double OwnAstAvg { get; set; }
    public double OwnStlAvg { get; set; }
    public double OwnBlkAvg { get; set; }
    public double OwnTovAvg { get; set; }
    public double OwnPfAvg { get; set; }

    // --- SAVUNMA (RAKİBİN ATTIKLARI) ---
    public double OppPtsAvg { get; set; } // Yediği Ortalama Sayı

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