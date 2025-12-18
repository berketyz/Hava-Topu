using System.ComponentModel.DataAnnotations;

namespace hava_topu.API.Models;

public class CreateNoteRequest
{
    [Required(ErrorMessage = "Content is required")]
    [MaxLength(500, ErrorMessage = "Note content cannot exceed 500 characters")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Note type is required")]
    [RegularExpression("^(Team|Game|Player)$", ErrorMessage = "Note type must be Team, Game, or Player")]
    public string NoteType { get; set; } = string.Empty;

    [Required(ErrorMessage = "Reference ID is required")]
    [MaxLength(100, ErrorMessage = "Reference ID cannot exceed 100 characters")]
    public string ReferenceId { get; set; } = string.Empty;

    [MaxLength(200, ErrorMessage = "Reference name cannot exceed 200 characters")]
    public string? ReferenceName { get; set; }
}

public class UpdateNoteRequest
{
    [Required(ErrorMessage = "Content is required")]
    [MaxLength(500, ErrorMessage = "Note content cannot exceed 500 characters")]
    public string Content { get; set; } = string.Empty;
}

public class UpdateNotePositionRequest
{
    [Required]
    public double PositionX { get; set; }
    
    [Required]
    public double PositionY { get; set; }
}

public class NoteResponse
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string NoteType { get; set; } = string.Empty;
    public string ReferenceId { get; set; } = string.Empty;
    public string? ReferenceName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public double PositionX { get; set; }
    public double PositionY { get; set; }
}

