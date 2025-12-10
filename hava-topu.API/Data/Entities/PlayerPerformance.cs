namespace hava_topu.API.Data.Entities;

// 1. MEVCUT: Sadece İç Saha / Deplasman
public class PlayerPerformanceLocation : PlayerPerformanceBase
{
    public string Location { get; set; } // "Home" - "Away"
}

// 2. YENİ: Sadece İlk 5 / Yedek
public class PlayerPerformanceStarter : PlayerPerformanceBase
{
    public string Role { get; set; } // "Starter" - "Bench"
}

// 3. YENİ: Hepsi Bir Arada (En Detaylı)
public class PlayerPerformanceDetailed : PlayerPerformanceBase
{
    public string Location { get; set; } // "Home" - "Away"
    public string Role { get; set; }     // "Starter" - "Bench"
}