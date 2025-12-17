namespace hava_topu.API.Data.Entities;

// Mevcut Tablo (İç Saha / Deplasman Ayrımı İçin)
public class TeamPerformance : TeamPerformanceBase
{
    public string Location { get; set; } // Home / Away
}

// Sezon Genel Ortalaması
public class TeamPerformanceOverall : TeamPerformanceBase
{
}

// Son 5 Maç Form Durumu
public class TeamPerformanceLast5 : TeamPerformanceBase
{
}