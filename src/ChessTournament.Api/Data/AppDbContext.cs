using ChessTournament.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ChessTournament.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Round> Rounds => Set<Round>();
    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tournament>(e =>
        {
            e.Property(t => t.Name).HasMaxLength(120);
            e.Property(t => t.Location).HasMaxLength(120);
        });

        modelBuilder.Entity<Player>(e =>
        {
            e.Property(p => p.Name).HasMaxLength(100);
            e.Property(p => p.Club).HasMaxLength(100);
        });

        modelBuilder.Entity<Round>(e =>
        {
            e.HasIndex(r => new { r.TournamentId, r.Number }).IsUnique();
            e.HasOne(r => r.ByePlayer).WithMany().HasForeignKey(r => r.ByePlayerId)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Game>(e =>
        {
            e.Property(g => g.Result).HasConversion<string>().HasMaxLength(10);
            e.HasIndex(g => new { g.RoundId, g.Board }).IsUnique();
            e.HasOne(g => g.WhitePlayer).WithMany().HasForeignKey(g => g.WhitePlayerId)
                .OnDelete(DeleteBehavior.NoAction);
            e.HasOne(g => g.BlackPlayer).WithMany().HasForeignKey(g => g.BlackPlayerId)
                .OnDelete(DeleteBehavior.NoAction);
        });
    }
}
