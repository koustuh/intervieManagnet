using Microsoft.EntityFrameworkCore;
using InterviewManagement.Backend.Models;

namespace InterviewManagement.Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // DbSets for all entities
        public DbSet<User> Users { get; set; }
        public DbSet<CandidateProfile> CandidateProfiles { get; set; }
        public DbSet<HRProfile> HRProfiles { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<Interview> Interviews { get; set; }
        public DbSet<InterviewRound> InterviewRounds { get; set; }
        public DbSet<InterviewQuestion> InterviewQuestions { get; set; }
        public DbSet<OfferDocument> OfferDocuments { get; set; }
        public DbSet<StatusHistory> StatusHistories { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships and constraints

            // User relationships
            modelBuilder.Entity<User>()
                .HasMany(u => u.JobApplications)
                .WithOne()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.InterviewsAsInterviewer)
                .WithOne(i => i.Interviewer)
                .OnDelete(DeleteBehavior.Restrict);

            // CandidateProfile relationship
            modelBuilder.Entity<CandidateProfile>()
                .HasOne(cp => cp.User)
                .WithOne(u => u.CandidateProfile)
                .OnDelete(DeleteBehavior.Cascade);

            // HRProfile relationship
            modelBuilder.Entity<HRProfile>()
                .HasOne(hp => hp.User)
                .WithOne(u => u.HRProfile)
                .OnDelete(DeleteBehavior.Cascade);

            // Company relationships
            modelBuilder.Entity<Company>()
                .HasMany(c => c.Employees)
                .WithOne(u => u.Company)
                .OnDelete(DeleteBehavior.Restrict);

            // JobApplication relationships
            modelBuilder.Entity<JobApplication>()
                .HasOne(ja => ja.Candidate)
                .WithMany(cp => cp.JobApplications)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<JobApplication>()
                .HasOne(ja => ja.Company)
                .WithMany(c => c.JobApplications)
                .OnDelete(DeleteBehavior.Restrict);

            // Interview relationships
            modelBuilder.Entity<Interview>()
                .HasOne(i => i.JobApplication)
                .WithMany(ja => ja.Interviews)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Interview>()
                .HasOne(i => i.Interviewer)
                .WithMany(u => u.InterviewsAsInterviewer)
                .OnDelete(DeleteBehavior.Restrict);

            // InterviewRound relationships
            modelBuilder.Entity<InterviewRound>()
                .HasOne(ir => ir.Interview)
                .WithMany(i => i.InterviewRounds)
                .OnDelete(DeleteBehavior.Cascade);

            // InterviewQuestion relationships
            modelBuilder.Entity<InterviewQuestion>()
                .HasOne(iq => iq.Interview)
                .WithMany(i => i.InterviewQuestions)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<InterviewQuestion>()
                .HasOne(iq => iq.InterviewRound)
                .WithMany(ir => ir.Questions)
                .OnDelete(DeleteBehavior.Restrict);

            // OfferDocument relationships
            modelBuilder.Entity<OfferDocument>()
                .HasOne(od => od.JobApplication)
                .WithMany(ja => ja.OfferDocuments)
                .OnDelete(DeleteBehavior.Cascade);

            // StatusHistory relationships
            modelBuilder.Entity<StatusHistory>()
                .HasOne(sh => sh.JobApplication)
                .WithMany(ja => ja.StatusHistory)
                .OnDelete(DeleteBehavior.Cascade);

            // AuditLog relationships
            modelBuilder.Entity<AuditLog>()
                .HasOne(al => al.User)
                .WithMany(u => u.AuditLogs)
                .OnDelete(DeleteBehavior.Cascade);

            // Add indexes for better query performance
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Company>()
                .HasIndex(c => c.Name);

            modelBuilder.Entity<JobApplication>()
                .HasIndex(ja => new { ja.CandidateId, ja.CompanyId });

            modelBuilder.Entity<Interview>()
                .HasIndex(i => i.JobApplicationId);

            modelBuilder.Entity<AuditLog>()
                .HasIndex(al => al.UserId);
        }
    }
}
