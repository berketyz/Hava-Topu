namespace hava_topu.API.Models;

public class ScrapeRequest
{
    // Yılları da sınırlayabiliriz ama şimdilik int kalması daha esnek.
    public int Year { get; set; } 
    
    // Artık string değil, seçmeli liste
    public List<NbaMonth> Months { get; set; } = new();
}