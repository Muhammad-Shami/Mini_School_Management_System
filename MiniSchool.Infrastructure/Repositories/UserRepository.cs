using Microsoft.EntityFrameworkCore;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;
using MiniSchool.Infrastructure.Persistence;

namespace MiniSchool.Infrastructure.Repositories;

public class UserRepository : GenericRepository<AppUser>, IUserRepository
{
    public UserRepository(SchoolDbContext context) : base(context) { }

    public async Task<AppUser?> GetByEmailAsync(string email)
    {
        return await DbSet.FirstOrDefaultAsync(u => u.Email == email);
    }
}
