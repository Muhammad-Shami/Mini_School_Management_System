using AutoMapper;
using MiniSchool.Application.DTOs;
using MiniSchool.Domain.Entities;

namespace MiniSchool.Application.Mapping;

// .AutoMapper profile: Entity aur DTO ke beech badalne ke saare rules ek jagah.
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // ---------- Student ----------
        CreateMap<Student, StudentDto>()
            .ForMember(dest => dest.FullName,
                opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));

        CreateMap<StudentCreateDto, Student>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.Enrollments, opt => opt.Ignore());

        CreateMap<StudentUpdateDto, Student>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.AdmissionNo, opt => opt.Ignore())
            .ForMember(dest => dest.DateOfBirth, opt => opt.Ignore())
            .ForMember(dest => dest.IsActive, opt => opt.Ignore())
            .ForMember(dest => dest.Enrollments, opt => opt.Ignore());

        // ---------- Class ----------
        CreateMap<SchoolClass, ClassDto>();

        CreateMap<ClassCreateDto, SchoolClass>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Enrollments, opt => opt.Ignore());

        // ---------- Enrollment ----------
        CreateMap<Enrollment, EnrollmentDto>()
            .ForMember(dest => dest.StudentName,
                opt => opt.MapFrom(src => src.Student.FirstName + " " + src.Student.LastName))
            .ForMember(dest => dest.ClassName,
                opt => opt.MapFrom(src => src.Class.Name));

        // ---------- Attendance ----------
        CreateMap<Attendance, AttendanceDto>()
            .ForMember(dest => dest.StudentName,
                opt => opt.MapFrom(src => src.Enrollment.Student.FirstName + " " + src.Enrollment.Student.LastName));

        CreateMap<AttendanceMarkDto, Attendance>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Enrollment, opt => opt.Ignore());

        // ---------- User ----------
        CreateMap<AppUser, UserDto>();
    }
}
