using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MiniSchool.Application.Common;
using MiniSchool.Application.Interfaces;
using MiniSchool.Application.Mapping;
using MiniSchool.Application.Services;
using MiniSchool.Infrastructure.Persistence;
using MiniSchool.Infrastructure.Repositories;
using MiniSchool.Infrastructure.Services;

namespace MiniSchool.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<SchoolDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<IClassRepository, ClassRepository>();
        services.AddScoped<IEnrollmentRepository, EnrollmentRepository>();
        services.AddScoped<IAttendanceRepository, AttendanceRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Authentication
        var jwtSection = configuration.GetSection("Jwt");
        var jwtSettings = new JwtSettings
        {
            Key = jwtSection["Key"]
                ?? throw new InvalidOperationException("appsettings.json mein Jwt:Key nahi mili"),
            Issuer = jwtSection["Issuer"] ?? "MiniSchool",
            Audience = jwtSection["Audience"] ?? "MiniSchoolUsers",
            ExpiryMinutes = int.TryParse(jwtSection["ExpiryMinutes"], out var minutes) ? minutes : 60
        };
        services.AddSingleton(jwtSettings);

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IAuthService, AuthService>();
        // AutoMapper
        services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());
        return services;
    }

}
