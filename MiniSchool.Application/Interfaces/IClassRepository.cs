using MiniSchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Interfaces
{
    public interface IClassRepository : IGenericRepository<SchoolClass>
    {
        Task<bool> NameExistsAsync(string name);
    }
}
