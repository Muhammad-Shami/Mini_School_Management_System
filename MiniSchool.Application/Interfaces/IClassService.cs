using MiniSchool.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Services
{
    public interface IClassService
    {
        Task<List<ClassDto>> GetAllAsync();
        Task<ClassDto> GetByIdAsync(int id);
        Task<ClassDto> CreateAsync(ClassCreateDto dto);
        Task DeleteAsync(int id);
    }
}
