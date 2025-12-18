using hava_topu.API.Data;
using hava_topu.API.Data.Entities;
using hava_topu.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace hava_topu.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly AppDbContext _context;

    public NotesController(AppDbContext context)
    {
        _context = context;
    }

    private int GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    [HttpGet]
    public async Task<IActionResult> GetAllNotes()
    {
        var userId = GetUserId();
        var notes = await _context.Notes
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.UpdatedAt)
            .Select(n => new NoteResponse
            {
                Id = n.Id,
                Content = n.Content,
                NoteType = n.NoteType,
                ReferenceId = n.ReferenceId,
                ReferenceName = n.ReferenceName,
                CreatedAt = n.CreatedAt,
                UpdatedAt = n.UpdatedAt,
                PositionX = n.PositionX,
                PositionY = n.PositionY
            })
            .ToListAsync();

        return Ok(notes);
    }

    [HttpGet("by-reference/{noteType}/{referenceId}")]
    public async Task<IActionResult> GetNotesByReference(string noteType, string referenceId)
    {
        var userId = GetUserId();
        var notes = await _context.Notes
            .Where(n => n.UserId == userId && n.NoteType == noteType && n.ReferenceId == referenceId)
            .OrderByDescending(n => n.UpdatedAt)
            .Select(n => new NoteResponse
            {
                Id = n.Id,
                Content = n.Content,
                NoteType = n.NoteType,
                ReferenceId = n.ReferenceId,
                ReferenceName = n.ReferenceName,
                CreatedAt = n.CreatedAt,
                UpdatedAt = n.UpdatedAt,
                PositionX = n.PositionX,
                PositionY = n.PositionY
            })
            .ToListAsync();

        return Ok(notes);
    }

    [HttpPost]
    public async Task<IActionResult> CreateNote([FromBody] CreateNoteRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetUserId();
        // Generate random initial position for new notes
        var random = new Random();
        var note = new Note
        {
            UserId = userId,
            Content = request.Content,
            NoteType = request.NoteType,
            ReferenceId = request.ReferenceId,
            ReferenceName = request.ReferenceName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            PositionX = random.Next(50, 500),
            PositionY = random.Next(50, 300)
        };

        _context.Notes.Add(note);
        await _context.SaveChangesAsync();

        var response = new NoteResponse
        {
            Id = note.Id,
            Content = note.Content,
            NoteType = note.NoteType,
            ReferenceId = note.ReferenceId,
            ReferenceName = note.ReferenceName,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt,
            PositionX = note.PositionX,
            PositionY = note.PositionY
        };

        return CreatedAtAction(nameof(GetNote), new { id = note.Id }, response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetNote(int id)
    {
        var userId = GetUserId();
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        if (note == null)
            return NotFound(new { error = "Note not found" });

        var response = new NoteResponse
        {
            Id = note.Id,
            Content = note.Content,
            NoteType = note.NoteType,
            ReferenceId = note.ReferenceId,
            ReferenceName = note.ReferenceName,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt,
            PositionX = note.PositionX,
            PositionY = note.PositionY
        };

        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateNote(int id, [FromBody] UpdateNoteRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetUserId();
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        if (note == null)
            return NotFound(new { error = "Note not found" });

        note.Content = request.Content;
        note.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var response = new NoteResponse
        {
            Id = note.Id,
            Content = note.Content,
            NoteType = note.NoteType,
            ReferenceId = note.ReferenceId,
            ReferenceName = note.ReferenceName,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt,
            PositionX = note.PositionX,
            PositionY = note.PositionY
        };

        return Ok(response);
    }

    [HttpPut("{id}/position")]
    public async Task<IActionResult> UpdateNotePosition(int id, [FromBody] UpdateNotePositionRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetUserId();
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        if (note == null)
            return NotFound(new { error = "Note not found" });

        note.PositionX = request.PositionX;
        note.PositionY = request.PositionY;
        note.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new { success = true });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteNote(int id)
    {
        var userId = GetUserId();
        var note = await _context.Notes
            .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

        if (note == null)
            return NotFound(new { error = "Note not found" });

        _context.Notes.Remove(note);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

