using Microsoft.EntityFrameworkCore;
using TouchlineFpl.Models;

namespace TouchlineFpl.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<FantasyTeam> FantasyTeams => Set<FantasyTeam>();
    public DbSet<TeamPlayer> TeamPlayers => Set<TeamPlayer>();
    public DbSet<LeagueSettings> LeagueSettings => Set<LeagueSettings>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Store Position enum as string ("GK", "DEF", "MID", "FWD") to match the Java DB schema
        modelBuilder.Entity<Player>()
            .Property(p => p.Position)
            .HasConversion<string>();

        // One-to-One: User <-> FantasyTeam
        modelBuilder.Entity<User>()
            .HasOne(u => u.FantasyTeam)
            .WithOne(t => t.User)
            .HasForeignKey<FantasyTeam>(t => t.UserId);

        // Cascade delete TeamPlayers when a FantasyTeam is deleted
        modelBuilder.Entity<FantasyTeam>()
            .HasMany(t => t.Picks)
            .WithOne(tp => tp.Team)
            .HasForeignKey(tp => tp.TeamId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
