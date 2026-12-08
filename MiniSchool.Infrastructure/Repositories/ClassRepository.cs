using Microsoft.EntityFrameworkCore;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;
using MiniSchool.Infrastructure.Persistence;

namespace MiniSchool.Infrastructure.Repositories;

public class ClassRepository : GenericRepository<SchoolClass>, IClassRepository
{
    public ClassRepository(SchoolDbContext context) : base(context) { }

    public async Task<bool> NameExistsAsync(string name)
    {
        return await DbSet.AnyAsync(c => c.Name == name);
    }
}
