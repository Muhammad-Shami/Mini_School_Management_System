using MiniSchool.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Interfaces
{
    public interface IAttendanceRepository
    {
        Task<List<AttendanceSummaryDto>> GetMonthlySummaryAsync(
            int classId, int year, int month);
    }
}
