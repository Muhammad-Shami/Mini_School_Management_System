using MiniSchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Interfaces
{
    public interface IClassRepository
    {
        Task<List<SchoolClass>> GetAllAsync();
        Task AddAsync(SchoolClass schoolClass);
    }
}
