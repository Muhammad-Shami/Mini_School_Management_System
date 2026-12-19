using Microsoft.EntityFrameworkCore;
using MiniSchool.Domain.Entities;

namespace MiniSchool.Infrastructure.Persistence;


//Database se baat karne wali class (EF Core).
//Har DbSet = database ki ek table.

public class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options)
        : base(options) { }

    public DbSet<Student> Students => Set<Student>();
    public DbSet<SchoolClass> Classes => Set<SchoolClass>();
    public DbSet<Enrollment> Enrollments => Set<Enrollment>();
    public DbSet<Attendance> Attendances => Set<Attendance>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- Students ----------
        modelBuilder.Entity<Student>(e =>
        {
            e.ToTable("Students");
            e.HasKey(x => x.Id);
            e.Property(x => x.AdmissionNo).HasMaxLength(20).IsRequired();
            e.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
            e.Property(x => x.LastName).HasMaxLength(50).IsRequired();
            e.Property(x => x.GuardianName).HasMaxLength(100).IsRequired();
            e.Property(x => x.GuardianPhone).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.AdmissionNo).IsUnique();   // admission number dobara nahi aa sakta
        });

        // ---------- Classes ----------,
        modelBuilder.Entity<SchoolClass>(e =>
        {
            e.ToTable("Classes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.Property(x => x.Description).HasMaxLength(200);
            e.HasIndex(x => x.Name).IsUnique();
        });

        // ---------- Enrollments ----------
        modelBuilder.Entity<Enrollment>(e =>
        {
            e.ToTable("Enrollments");
            e.HasKey(x => x.Id);
            e.Property(x => x.AcademicYear).HasMaxLength(20).IsRequired();

            e.HasOne(x => x.Student)
                .WithMany(s => s.Enrollments)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Class)
                .WithMany(c => c.Enrollments)
                .HasForeignKey(x => x.ClassId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ek student, ek class, ek saal = sirf ek enrollment
            e.HasIndex(x => new { x.StudentId, x.ClassId, x.AcademicYear }).IsUnique();
        });

        // ---------- Attendances ----------
        modelBuilder.Entity<Attendance>(e =>
        {
            e.ToTable("Attendances");
            e.HasKey(x => x.Id);
            e.Property(x => x.Remarks).HasMaxLength(200);

            e.HasOne(x => x.Enrollment)
                .WithMany(en => en.Attendances)
                .HasForeignKey(x => x.EnrollmentId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ek enrollment ki ek date par sirf ek attendance
            e.HasIndex(x => new { x.EnrollmentId, x.Date }).IsUnique();
        });

        // ---------- Users ----------
        modelBuilder.Entity<AppUser>(e =>
        {
            e.ToTable("AppUsers");
            e.HasKey(x => x.Id);
            e.Property(x => x.Email).HasMaxLength(150).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
            e.Property(x => x.Role).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });
    }
}
