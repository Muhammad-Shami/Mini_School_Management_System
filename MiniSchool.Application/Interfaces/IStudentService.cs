using MiniSchool.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Services
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllAsync(string? search);
        Task<StudentDto> GetByIdAsync(int id);
        Task<StudentDto> CreateAsync(StudentCreateDto dto);
        Task<StudentDto> UpdateAsync(int id, StudentUpdateDto dto);
        Task DeleteAsync(int id);
    }

}
