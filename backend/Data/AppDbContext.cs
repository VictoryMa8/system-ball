using Microsoft.EntityFrameworkCore;
using SystemBall.Api.Models;

namespace SystemBall.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Scenario> Scenarios => Set<Scenario>();
    public DbSet<Choice> Choices => Set<Choice>();
    public DbSet<Profile> Profiles => Set<Profile>();
    public DbSet<Attempt> Attempts => Set<Attempt>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Scenario>(e =>
        {
            e.HasIndex(s => s.Slug).IsUnique();
            e.HasIndex(s => s.Round).IsUnique();
            e.HasMany(s => s.Choices)
             .WithOne(c => c.Scenario!)
             .HasForeignKey(c => c.ScenarioId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Profile>(e =>
        {
            e.HasIndex(p => p.Handle).IsUnique();
        });

        b.Entity<Attempt>(e =>
        {
            // One attempt row per profile+scenario; we update it on replay.
            e.HasIndex(a => new { a.ProfileId, a.ScenarioId }).IsUnique();
            e.HasOne(a => a.Profile)
             .WithMany(p => p.Attempts)
             .HasForeignKey(a => a.ProfileId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(a => a.Scenario)
             .WithMany()
             .HasForeignKey(a => a.ScenarioId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(a => a.Choice)
             .WithMany()
             .HasForeignKey(a => a.ChoiceId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
