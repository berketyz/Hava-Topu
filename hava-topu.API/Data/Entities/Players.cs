using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Data.Entities;

public class Player
{
    [Key]
    public int Id { get; set; }

    public string BbrId { get; set; } 
    public string FullName { get; set; }

    // Detay Bilgiler
    public string? Position { get; set; }
    public string? Height { get; set; } 
    public string? Weight { get; set; }
    public string? BirthDate { get; set; }
    public string? Shoots { get; set; } 

    // YENİ EKLENENLER
    public string? CurrentTeamCode { get; set; } // Örn: LAL
    public string? JerseyNumber { get; set; }    // Örn: 23 (String tutalım, bazen 00 oluyor)

    public bool NeedsProfileUpdate { get; set; } = true;
}