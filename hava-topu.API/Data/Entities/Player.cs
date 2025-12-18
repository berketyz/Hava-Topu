using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

public class Player
{
    [Key]
    public int Id { get; set; }

    public string BbrId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;

    // Profile details
    public string? Position { get; set; }
    public string? Height { get; set; } 
    public string? Weight { get; set; }
    public string? BirthDate { get; set; }
    public string? Shoots { get; set; } 

    public string? CurrentTeamCode { get; set; }
    public string? JerseyNumber { get; set; }    

    public bool NeedsProfileUpdate { get; set; } = true;
}

