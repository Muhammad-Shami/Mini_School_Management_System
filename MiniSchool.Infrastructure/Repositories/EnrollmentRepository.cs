using Microsoft.EntityFrameworkCore;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;
using MiniSchool.Infrastructure.Persistence;

namespace MiniSchool.Infrastructure.Repositories;

public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository
{
    public EnrollmentRepository(SchoolDbContext context) : base(context) { }

    public async Task<bool> ExistsAsync(int studentId, int classId, string academicYear)
    {
        return await DbSet.AnyAsync(e =>
            e.StudentId == studentId &&
            e.ClassId == classId &&
            e.AcademicYear == academicYear);
    }

    public async Task<Enrollment?> GetWithDetailsAsync(int id)
    {
        return await DbSet
            .AsNoTracking()
            .Include(e => e.Student)
            .Include(e => e.Class)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<Enrollment>> GetByClassAsync(int classId)
    {
        return await DbSet
            .AsNoTracking()
            .Include(e => e.Student)
            .Include(e => e.Class)
            .Where(e => e.ClassId == classId && e.IsActive)
            .OrderBy(e => e.Student.FirstName)
            .ToListAsync();
    }
}
