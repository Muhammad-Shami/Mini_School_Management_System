using AutoMapper;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;

namespace MiniSchool.Application.Services;

public class EnrollmentService : IEnrollmentService
{
    private readonly IEnrollmentRepository _enrollments;
    private readonly IStudentRepository _students;
    private readonly IClassRepository _classes;
    private readonly IMapper _mapper;

    public EnrollmentService(
        IEnrollmentRepository enrollments,
        IStudentRepository students,
        IClassRepository classes,
        IMapper mapper)
    {
        _enrollments = enrollments;
        _students = students;
        _classes = classes;
        _mapper = mapper;
    }

    public async Task<EnrollmentDto> EnrollAsync(EnrollmentCreateDto dto)
    {
        var student = await _students.GetByIdAsync(dto.StudentId)
            ?? throw new NotFoundException($"Student {dto.StudentId} not found");

        if (!student.IsActive)
            throw new BadRequestException("This student is not active");

        _ = await _classes.GetByIdAsync(dto.ClassId)
            ?? throw new NotFoundException($"Class {dto.ClassId} not found");

        if (await _enrollments.ExistsAsync(dto.StudentId, dto.ClassId, dto.AcademicYear))
            throw new ConflictException("Student is already enrolled in this class for the given academic year");

        var enrollment = new Enrollment
        {
            StudentId = dto.StudentId,
            ClassId = dto.ClassId,
            AcademicYear = dto.AcademicYear,
            EnrolledOn = DateOnly.FromDateTime(DateTime.Today),
            IsActive = true
        };

        var created = await _enrollments.AddAsync(enrollment);

        // Student aur Class ka naam DTO mein dikhane ke liye dobara details ke saath lete hain.
        var withDetails = await _enrollments.GetWithDetailsAsync(created.Id);
        return _mapper.Map<EnrollmentDto>(withDetails);
    }

    public async Task<List<EnrollmentDto>> GetByClassAsync(int classId)
    {
        _ = await _classes.GetByIdAsync(classId)
            ?? throw new NotFoundException($"Class {classId} not found");

        var list = await _enrollments.GetByClassAsync(classId);
        return _mapper.Map<List<EnrollmentDto>>(list);
    }
}
