using hava_topu.API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace hava_topu.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // --- 1. HAM MAÇ VERİLERİ ---
    public DbSet<GameCurrent> GamesCurrent { get; set; }
    public DbSet<PlayerStatCurrent> PlayerStatsCurrent { get; set; }
    
    // --- 2. MASTER TABLOLAR ---
    public DbSet<Player> Players { get; set; }
    public DbSet<TeamStanding> TeamStandings { get; set; }
    
    // --- 3. TAKIM ANALİZLERİ ---
    public DbSet<TeamPerformance> TeamPerformances { get; set; } // Home/Away
    public DbSet<TeamPerformanceOverall> TeamPerformancesOverall { get; set; } // Genel
    public DbSet<TeamPerformanceLast5> TeamPerformancesLast5 { get; set; } // Son 5 Maç

    // --- 4. OYUNCU ANALİZLERİ ---
    public DbSet<PlayerPerformanceLocation> PlayerPerformancesByLocation { get; set; } // Home/Away
    public DbSet<PlayerPerformanceStarter> PlayerPerformancesByRole { get; set; } // Starter/Bench
    public DbSet<PlayerPerformanceDetailed> PlayerPerformancesDetailed { get; set; } // Detaylı
    public DbSet<PlayerPerformanceOverall> PlayerPerformancesOverall { get; set; } // Genel
    public DbSet<PlayerPerformanceLast5> PlayerPerformancesLast5 { get; set; } // Son 5 Maç

    public DbSet<PlayerStatQuarterly> PlayerStatsQuarterly { get; set; }

    // --- 5. KULLANICI VE NOTLAR ---
    public DbSet<User> Users { get; set; }
    public DbSet<Note> Notes { get; set; }
}