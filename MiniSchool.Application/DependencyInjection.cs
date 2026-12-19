using Microsoft.Extensions.DependencyInjection;
using MiniSchool.Application.Interfaces;
using MiniSchool.Application.Mapping;
using MiniSchool.Application.Services;

namespace MiniSchool.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // AutoMapper: MappingProfile ke rules register karta hai.
        services.AddAutoMapper(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });

        // Services: Controller inhe interface ke zariye maangta hai.
        services.AddScoped<IStudentService, StudentService>();
        services.AddScoped<IClassService, ClassService>();
        services.AddScoped<IEnrollmentService, EnrollmentService>();
        services.AddScoped<IAttendanceService, AttendanceService>();

        return services;
    }
}
