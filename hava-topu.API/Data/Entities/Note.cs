using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace hava_topu.API.Data.Entities;

public class Note
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    [MaxLength(500)]
    public string Content { get; set; } = string.Empty;

    // Note type: "Team", "Game", or "Player"
    [Required]
    [MaxLength(20)]
    public string NoteType { get; set; } = string.Empty;

    // Reference ID based on NoteType
    // For Team: TeamCode (string)
    // For Game: GameId (string)
    // For Player: PlayerName (string)
    [Required]
    [MaxLength(100)]
    public string ReferenceId { get; set; } = string.Empty;

    // Optional: Display name for the reference
    [MaxLength(200)]
    public string? ReferenceName { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Position on the board (for drag and drop)
    public double PositionX { get; set; } = 0;
    public double PositionY { get; set; } = 0;

    // Navigation property
    [ForeignKey("UserId")]
    public User User { get; set; } = null!;
}

