using Microsoft.EntityFrameworkCore;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;
using MiniSchool.Infrastructure.Persistence;

namespace MiniSchool.Infrastructure.Repositories;

public class AttendanceRepository : GenericRepository<Attendance>, IAttendanceRepository
{
    public AttendanceRepository(SchoolDbContext context) : base(context) { }

    public async Task<bool> ExistsAsync(int enrollmentId, DateOnly date)
    {
        return await DbSet.AnyAsync(a => a.EnrollmentId == enrollmentId && a.Date == date);
    }

    public async Task<List<Attendance>> GetByEnrollmentAsync(int enrollmentId)
    {
        return await DbSet
            .AsNoTracking()
            .Include(a => a.Enrollment)
                .ThenInclude(e => e.Student)
            .Where(a => a.EnrollmentId == enrollmentId)
            .OrderByDescending(a => a.Date)
            .ToListAsync();
    }

    // Stored procedure call: usp_GetMonthlyAttendanceSummary
    // {classId}, {year}, {month} automatic SQL parameters ban jate hain (SQL injection se bachav).
    public async Task<List<AttendanceSummaryDto>> GetMonthlySummaryAsync(
        int classId, int year, int month)
    {
        return await Context.Database
            .SqlQuery<AttendanceSummaryDto>(
                $"EXEC dbo.usp_GetMonthlyAttendanceSummary {classId}, {year}, {month}")
            .ToListAsync();
    }
}
