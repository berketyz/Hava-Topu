namespace hava_topu.API.Models;

public class ScrapeRequest
{

    public int Year { get; set; } 
    

    public List<NbaMonth> Months { get; set; } = new();
}