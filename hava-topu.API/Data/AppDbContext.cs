using hava_topu.API.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace hava_topu.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // GÜNCEL MAÇLAR VE OYUNCULAR
    public DbSet<GameCurrent> GamesCurrent { get; set; }
    public DbSet<PlayerStatCurrent> PlayerStatsCurrent { get; set; }
    
    // ANALİZ TABLOLARI
    public DbSet<TeamPerformance> TeamPerformances { get; set; }
    public DbSet<PlayerPerformanceLocation> PlayerPerformancesByLocation { get; set; }
    public DbSet<PlayerPerformanceStarter> PlayerPerformancesByRole { get; set; }
    public DbSet<PlayerPerformanceDetailed> PlayerPerformancesDetailed { get; set; }

    // MASTER VERİLER
    public DbSet<Player> Players { get; set; }
    public DbSet<TeamStanding> TeamStandings { get; set; }
    
    // (PlayerStatQuarterly durabilir, henüz kullanmıyoruz ama zararı yok)
    public DbSet<PlayerStatQuarterly> PlayerStatsQuarterly { get; set; }
}