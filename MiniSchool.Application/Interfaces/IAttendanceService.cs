using MiniSchool.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Services
{
    public interface IAttendanceService
    {
        Task<AttendanceDto> MarkAsync(AttendanceMarkDto dto);
        Task<List<AttendanceDto>> GetByEnrollmentAsync(int enrollmentId);
        Task<List<AttendanceSummaryDto>> GetMonthlySummaryAsync(int classId, int year, int month);
    }
}
