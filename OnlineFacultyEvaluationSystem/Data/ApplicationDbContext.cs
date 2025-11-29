using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OnlineFacultyEvaluationSystem.Models;
using System.Reflection.Emit;


namespace TeachersEvaluationSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Questionnaire> Questionnaires { get; set; }
        public DbSet<Evaluation> Evaluations { get; set; }
        public DbSet<EvaluationItem> EvaluationItems { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Evaluation>()
            .HasOne(e => e.Teacher)
            .WithMany(t => t.Evaluations)
            .HasForeignKey(e => e.TeacherId)
            .OnDelete(DeleteBehavior.Restrict); // or NoAction

            builder.Entity<Evaluation>()
           .HasOne(e => e.Subject)
           .WithMany(s => s.Evaluations)
           .HasForeignKey(e => e.SubjectId)
           .OnDelete(DeleteBehavior.Restrict); // prevent multiple cascade paths

        }

    }
}
