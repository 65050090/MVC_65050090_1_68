using JobFair.Models;
using Microsoft.EntityFrameworkCore;

namespace JobFair.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options) { }

        public DbSet<Company> Companies => Set<Company>();
        public DbSet<Job> Jobs => Set<Job>();
        public DbSet<Candidate> Candidates => Set<Candidate>();
        public DbSet<Application> Applications => Set<Application>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Key & Constraints (8 หลัก ตัวแรกไม่เป็น 0 => เก็บเป็น string + validate ที่ Model)
            modelBuilder.Entity<Company>().HasKey(x => x.CompanyId);
            modelBuilder.Entity<Job>().HasKey(x => x.JobId);
            modelBuilder.Entity<Candidate>().HasKey(x => x.CandidateId);

            modelBuilder.Entity<Job>()
                .HasOne(j => j.Company)
                .WithMany(c => c.Jobs)
                .HasForeignKey(j => j.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.Job)
                .WithMany()
                .HasForeignKey(a => a.JobId);

            modelBuilder.Entity<Application>()
                .HasOne(a => a.Candidate)
                .WithMany()
                .HasForeignKey(a => a.CandidateId);
        }
    }
}
