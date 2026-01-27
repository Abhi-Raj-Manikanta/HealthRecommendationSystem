using Microsoft.EntityFrameworkCore;
using HealthRecommendationProject.Data.Entities;

namespace HealthRecommendationProject.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<DiabetesAssessment> DiabetesAssessments { get; set; }
        public DbSet<CardiovascularAssessment> CardiovascularAssessments { get; set; }
        public DbSet<ObesityAssessment> ObesityAssessments { get; set; }
        public DbSet<HealthRecommendation> HealthRecommendations { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure User entity
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                
                // One-to-One relationship with UserProfile
                entity.HasOne(u => u.UserProfile)
                    .WithOne(p => p.User)
                    .HasForeignKey<UserProfile>(p => p.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure UserProfile entity
            modelBuilder.Entity<UserProfile>(entity =>
            {
                entity.HasKey(e => e.ProfileId);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.UpdatedDate).HasDefaultValueSql("GETDATE()");
            });

            // Configure DiabetesAssessment entity
            modelBuilder.Entity<DiabetesAssessment>(entity =>
            {
                entity.HasKey(e => e.AssessmentId);
                entity.Property(e => e.AssessmentDate).HasDefaultValueSql("GETDATE()");
                
                entity.HasOne(d => d.User)
                    .WithMany(u => u.DiabetesAssessments)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure CardiovascularAssessment entity
            modelBuilder.Entity<CardiovascularAssessment>(entity =>
            {
                entity.HasKey(e => e.AssessmentId);
                entity.Property(e => e.AssessmentDate).HasDefaultValueSql("GETDATE()");
                
                entity.HasOne(c => c.User)
                    .WithMany(u => u.CardiovascularAssessments)
                    .HasForeignKey(c => c.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure ObesityAssessment entity
            modelBuilder.Entity<ObesityAssessment>(entity =>
            {
                entity.HasKey(e => e.AssessmentId);
                entity.Property(e => e.AssessmentDate).HasDefaultValueSql("GETDATE()");
                
                entity.HasOne(o => o.User)
                    .WithMany(u => u.ObesityAssessments)
                    .HasForeignKey(o => o.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure HealthRecommendation entity
            modelBuilder.Entity<HealthRecommendation>(entity =>
            {
                entity.HasKey(e => e.RecommendationId);
                entity.Property(e => e.CreatedDate).HasDefaultValueSql("GETDATE()");
                
                entity.HasOne(h => h.User)
                    .WithMany(u => u.HealthRecommendations)
                    .HasForeignKey(h => h.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure AuditLog entity
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.AuditId);
                entity.Property(e => e.Timestamp).HasDefaultValueSql("GETDATE()");
                
                entity.HasOne(a => a.User)
                    .WithMany(u => u.AuditLogs)
                    .HasForeignKey(a => a.UserId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
