using Microsoft.EntityFrameworkCore;
using ProfileGenie.Data.Entities;

namespace ProfileGenie.Data.Context;

/// <summary>
/// Database context for the Profile Genie application.
/// </summary>
public class ProfileGenieDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ProfileGenieDbContext"/> class.
    /// </summary>
    public ProfileGenieDbContext(DbContextOptions<ProfileGenieDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the researcher profiles DbSet.
    /// </summary>
    public DbSet<ResearcherProfile> ResearcherProfiles { get; set; } = null!;

    /// <summary>
    /// Gets or sets the study applications DbSet.
    /// </summary>
    public DbSet<StudyApplication> StudyApplications { get; set; } = null!;

    /// <summary>
    /// Gets or sets the automation jobs DbSet.
    /// </summary>
    public DbSet<AutomationJob> AutomationJobs { get; set; } = null!;

    /// <summary>
    /// Configures the model and relationships.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure ResearcherProfile entity
        modelBuilder.Entity<ResearcherProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Institution).HasMaxLength(200);
            entity.Property(e => e.Department).HasMaxLength(200);
            entity.Property(e => e.ResearchArea).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Configure StudyApplication entity
        modelBuilder.Entity<StudyApplication>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.StudyTitle).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.Platform).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.HasOne(e => e.ResearcherProfile)
                .WithMany(r => r.StudyApplications)
                .HasForeignKey(e => e.ResearcherProfileId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure AutomationJob entity
        modelBuilder.Entity<AutomationJob>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.JobType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.HasOne(e => e.StudyApplication)
                .WithMany(s => s.AutomationJobs)
                .HasForeignKey(e => e.StudyApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
