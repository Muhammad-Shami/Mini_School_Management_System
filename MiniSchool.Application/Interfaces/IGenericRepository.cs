using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Interfaces
{
    //Generic Repository: har table ka common kaam (Get, Add, Update, Delete) ek hi jagah.
    public interface IGenericRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task<bool> DeleteAsync(int id);
    }
}
