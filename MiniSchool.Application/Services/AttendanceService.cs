using AutoMapper;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;

namespace MiniSchool.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendance;
    private readonly IEnrollmentRepository _enrollments;
    private readonly IMapper _mapper;

    public AttendanceService(
        IAttendanceRepository attendance,
        IEnrollmentRepository enrollments,
        IMapper mapper)
    {
        _attendance = attendance;
        _enrollments = enrollments;
        _mapper = mapper;
    }

    public async Task<AttendanceDto> MarkAsync(AttendanceMarkDto dto)
    {
        var enrollment = await _enrollments.GetByIdAsync(dto.EnrollmentId)
            ?? throw new NotFoundException($"Enrollment {dto.EnrollmentId} not found");

        if (!enrollment.IsActive)
            throw new BadRequestException("This enrollment is not active");

        if (dto.Date > DateOnly.FromDateTime(DateTime.Today))
            throw new BadRequestException("Attendance cannot be marked for future dates");

        if (await _attendance.ExistsAsync(dto.EnrollmentId, dto.Date))
            throw new ConflictException("Attendance for this date is already marked");

        var attendance = _mapper.Map<Attendance>(dto);
        await _attendance.AddAsync(attendance);

        var list = await _attendance.GetByEnrollmentAsync(dto.EnrollmentId);
        var saved = list.First(a => a.Date == dto.Date);
        return _mapper.Map<AttendanceDto>(saved);
    }

    public async Task<List<AttendanceDto>> GetByEnrollmentAsync(int enrollmentId)
    {
        _ = await _enrollments.GetByIdAsync(enrollmentId)
            ?? throw new NotFoundException($"Enrollment {enrollmentId} not found");

        var list = await _attendance.GetByEnrollmentAsync(enrollmentId);
        return _mapper.Map<List<AttendanceDto>>(list);
    }

    public async Task<List<AttendanceSummaryDto>> GetMonthlySummaryAsync(int classId, int year, int month)
    {
        if (month < 1 || month > 12)
            throw new BadRequestException("Month must be between 1 and 12");
        if (year < 2000 || year > 2100)
            throw new BadRequestException("Year must be between 2000 and 2100");

        return await _attendance.GetMonthlySummaryAsync(classId, year, month);
    }
}
