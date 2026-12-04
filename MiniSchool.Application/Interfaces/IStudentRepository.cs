using MiniSchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<Student>> GetAllAsync(string? search); // Bringing all students from database, optionally filtered by a search term it may be a student name or admission number.
        Task<Student?> GetByIdAsync(int id);// Fetching a specific student by their (ID) and it can return null if not found.
        Task<bool> AdmissionNoExistsAsync(string admissionNo);
        Task AddAsync(Student student);
        Task SaveChangesAsync();

    }
}
