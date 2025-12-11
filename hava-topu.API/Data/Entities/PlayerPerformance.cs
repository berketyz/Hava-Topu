namespace hava_topu.API.Data.Entities;

// 1. İÇ SAHA / DEPLASMAN ANALİZİ
public class PlayerPerformanceLocation : PlayerPerformanceBase
{
    public string Location { get; set; } 
}

// 2. ROL ANALİZİ (İLK 5 / YEDEK)
public class PlayerPerformanceStarter : PlayerPerformanceBase
{
    public string Role { get; set; } 
}

// 3. DETAYLI ANALİZ
public class PlayerPerformanceDetailed : PlayerPerformanceBase
{
    public string Location { get; set; } 
    public string Role { get; set; }     
}

// 4. SEZON GENEL ORTALAMASI
public class PlayerPerformanceOverall : PlayerPerformanceBase
{
}

// 5. SON 5 MAÇ PERFORMANSI
public class PlayerPerformanceLast5 : PlayerPerformanceBase
{
}