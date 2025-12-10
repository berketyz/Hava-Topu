using hava_topu.API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace hava_topu.API.Data;

// ...
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<GameCurrent> GamesCurrent { get; set; }
    public DbSet<PlayerStatCurrent> PlayerStatsCurrent { get; set; }
    public DbSet<TeamPerformance> TeamPerformances { get; set; }

    // YENİ 3 ANALİZ TABLOSU
    public DbSet<PlayerPerformanceLocation> PlayerPerformancesByLocation { get; set; }
    public DbSet<PlayerPerformanceStarter> PlayerPerformancesByRole { get; set; }
    public DbSet<PlayerPerformanceDetailed> PlayerPerformancesDetailed { get; set; }

    public DbSet<PlayerStatQuarterly> PlayerStatsQuarterly { get; set; }
}

