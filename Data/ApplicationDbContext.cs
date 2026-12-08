using Microsoft.EntityFrameworkCore;
using PROJEKATgAspDotNet.Models;

namespace PROJEKATgAspDotNet.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProctoringContactRequest> ContactRequests => Set<ProctoringContactRequest>();
        public DbSet<ProctoringInquiryType> InquiryTypes => Set<ProctoringInquiryType>();
        public DbSet<ProctoringNode> ProctoringNodes => Set<ProctoringNode>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProctoringInquiryType>().HasData(
                new ProctoringInquiryType { Id = 1, Name = "Remote Exam Setup" },
                new ProctoringInquiryType { Id = 2, Name = "Prompt Injection & AI Security" },
                new ProctoringInquiryType { Id = 3, Name = "Other Proctoring Products" }
            );
        }
    }
}