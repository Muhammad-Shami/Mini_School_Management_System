using MiniSchool.Application.DTOs;
using MiniSchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Interfaces
{
    public interface IAttendanceRepository : IGenericRepository<Attendance>
    {
        // Is enrollment ki is date ki attendance pehle se lagi hui to nahi?
        Task<bool> ExistsAsync(int enrollmentId, DateOnly date);

        // Ek enrollment ki saari attendance (student ka naam ke saath).
        Task<List<Attendance>> GetByEnrollmentAsync(int enrollmentId);

        // Stored procedure se mahine ki summary.
        Task<List<AttendanceSummaryDto>> GetMonthlySummaryAsync(
            int classId, int year, int month);
    }
}
