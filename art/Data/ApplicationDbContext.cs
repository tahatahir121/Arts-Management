using Microsoft.EntityFrameworkCore;

namespace art.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AdminLoginModel> Admins { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Student> Students { get; set; }

        public DbSet<Competition> Competitions { get; set; }

        public DbSet<Submission> Submissions { get; set; }
        public DbSet<Award> Awards { get; set; }

        public DbSet<Exhibition> Exhibitions { get; set; }

        public DbSet<ExhibitionEntry> ExhibitionEntries { get; set; }
    }
}