using Microsoft.EntityFrameworkCore;
using WtLab12Music.Razor.Models;
namespace WtLab12Music.Razor.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public const string Schema = "wt12";
    // Keep the final WT-8 description field enabled in all WT-12 runs.
    public static bool InitialStage => false;
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<User> Users => Set<User>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        var track = modelBuilder.Entity<Track>();
        track.ToTable("Tracks", Schema);
        track.HasKey(t => t.Id);
        track.Property(t => t.Id).UseIdentityByDefaultColumn().HasIdentityOptions(startValue: 8);
        track.Property(t => t.Title).HasMaxLength(80).IsRequired();
        track.Property(t => t.ArtistName).HasMaxLength(80).IsRequired();
        track.Property(t => t.AlbumTitle).HasMaxLength(80).IsRequired();
        track.Property(t => t.Genre).HasMaxLength(40).IsRequired();
        if (InitialStage)
            track.Ignore(t => t.Description);
        else
            track.Property(t => t.Description).HasMaxLength(500).HasDefaultValue("").IsRequired();
        track.HasData(SeedTracks.All);
        // Baseline migration is generated before adding Users.
        if (Environment.GetEnvironmentVariable("WT12_SCHEMA_STAGE") == "baseline")
        {
            modelBuilder.Ignore<User>();
            return;
        }
        var user = modelBuilder.Entity<User>();
        user.ToTable("Users", Schema);
        user.HasKey(x => x.Id);
        user.HasIndex(x => x.Login).IsUnique();
        user.Property(x => x.Login).HasMaxLength(50).IsRequired();
        user.Property(x => x.Password).HasMaxLength(100).IsRequired();
    }
}
