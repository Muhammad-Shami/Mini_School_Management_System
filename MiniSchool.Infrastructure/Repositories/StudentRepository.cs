using Microsoft.EntityFrameworkCore;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;
using MiniSchool.Infrastructure.Persistence;

namespace MiniSchool.Infrastructure.Repositories;

public class StudentRepository : GenericRepository<Student>, IStudentRepository
{
    public StudentRepository(SchoolDbContext context) : base(context) { }

    public async Task<List<Student>> SearchAsync(string? search)
    {
        var query = DbSet.AsNoTracking().Where(s => s.IsActive);

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();
            query = query.Where(s =>
                s.AdmissionNo.Contains(search) ||
                s.FirstName.Contains(search) ||
                s.LastName.Contains(search));
        }

        return await query.OrderBy(s => s.FirstName).ToListAsync();
    }

    public async Task<bool> AdmissionNoExistsAsync(string admissionNo)
    {
        return await DbSet.AnyAsync(s => s.AdmissionNo == admissionNo);
    }
}
