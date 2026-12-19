using MiniSchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Interfaces
{
    public interface IEnrollmentRepository : IGenericRepository<Enrollment>
    {
        // Pehle se enroll to nahi? (same student, same class, same saal)
        Task<bool> ExistsAsync(int studentId, int classId, string academicYear);

        // Student aur Class ka naam saath lekar aata hai (Include).
        Task<Enrollment?> GetWithDetailsAsync(int id);
        Task<List<Enrollment>> GetByClassAsync(int classId);
    }
}

