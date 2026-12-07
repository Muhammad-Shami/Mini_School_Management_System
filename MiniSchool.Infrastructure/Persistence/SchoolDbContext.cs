using Microsoft.EntityFrameworkCore;
using MiniSchool.Domain.Entities;

namespace MiniSchool.Infrastructure.Persistence
{ 

    public class SchoolDbContext : DbContext
    {
        public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<SchoolClass> Classes => Set<SchoolClass>();
        public DbSet<Enrollment> Enrollments => Set<Enrollment>();
        public DbSet<Attendance> Attendances => Set<Attendance>();
        public DbSet<AppUser> AppUsers => Set<AppUser>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>()
                .HasIndex(x => x.AdmissionNo).IsUnique();

            modelBuilder.Entity<Student>()
                .Property(x => x.AdmissionNo).HasMaxLength(30).IsRequired();

            modelBuilder.Entity<Student>()
                .Property(x => x.FirstName).HasMaxLength(100).IsRequired();

            modelBuilder.Entity<SchoolClass>()
                .HasIndex(x => x.Name).IsUnique();

            modelBuilder.Entity<Enrollment>()
                .HasOne(x => x.Student).WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.StudentId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Enrollment>()
                .HasOne(x => x.Class).WithMany(x => x.Enrollments)
                .HasForeignKey(x => x.ClassId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Attendance>()
                .HasOne(x => x.Enrollment).WithMany(x => x.Attendances)
                .HasForeignKey(x => x.EnrollmentId).OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Attendance>()
                .HasIndex(x => new { x.EnrollmentId, x.Date }).IsUnique();

            modelBuilder.Entity<Attendance>()
                .Property(x => x.Status).HasConversion<string>().HasMaxLength(20);

            modelBuilder.Entity<AppUser>()
                .HasIndex(x => x.Email).IsUnique();
        }
    }
}

