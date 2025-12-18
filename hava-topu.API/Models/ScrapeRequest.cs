using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Models;

public class ScrapeRequest
{
    [Required(ErrorMessage = "Year is required")]
    [Range(2000, 2100, ErrorMessage = "Year must be between 2000 and 2100")]
    public int Year { get; set; } 
    
    [Required(ErrorMessage = "At least one month is required")]
    [MinLength(1, ErrorMessage = "At least one month must be specified")]
    public List<NbaMonth> Months { get; set; } = new();
}