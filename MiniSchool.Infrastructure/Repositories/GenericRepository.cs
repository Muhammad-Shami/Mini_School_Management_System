
using Microsoft.EntityFrameworkCore;
using MiniSchool.Application.Interfaces;
using MiniSchool.Infrastructure.Persistence;

namespace MiniSchool.Infrastructure.Repositories;


//Ek hi class jo kisi bhi entity ka Get/Add/Update/Delete kar sakti hai.

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly SchoolDbContext Context;
    protected readonly DbSet<T> DbSet;

    public GenericRepository(SchoolDbContext context)
    {
        Context = context;
        DbSet = context.Set<T>();
    }

    public virtual async Task<List<T>> GetAllAsync()
    {
        return await DbSet.AsNoTracking().ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await DbSet.FindAsync(id);
    }

    public virtual async Task<T> AddAsync(T entity)
    {
        DbSet.Add(entity);
        await Context.SaveChangesAsync();
        return entity;
    }

    public virtual async Task UpdateAsync(T entity)
    {
        DbSet.Update(entity);
        await Context.SaveChangesAsync();
    }

    public virtual async Task<bool> DeleteAsync(int id)
    {
        var entity = await DbSet.FindAsync(id);
        if (entity is null)
            return false;

        DbSet.Remove(entity);
        await Context.SaveChangesAsync();
        return true;
    }
}
