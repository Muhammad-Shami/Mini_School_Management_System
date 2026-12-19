using AutoMapper;
using Microsoft.IdentityModel.Tokens;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Application.Services;
using MiniSchool.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace MiniSchool.Infrastructure.Services;

public class AuthService : IAuthService
{
    private static readonly string[] AllowedRoles = { "Admin", "Teacher", "Student" };

    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly JwtSettings _jwt;
    private readonly IMapper _mapper;

    public AuthService(
        IUserRepository users,
        IPasswordHasher hasher,
        JwtSettings jwt,
        IMapper mapper)
    {
        _users = users;
        _hasher = hasher;
        _jwt = jwt;
        _mapper = mapper;
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        var user = await _users.GetByEmailAsync(email);

        // Email ya password galat ho to same jawab (hacker ko hint nahi milta)
        if (user is null || !user.IsActive || !_hasher.Verify(password, user.PasswordHash))
            return null;

        return CreateToken(user);
    }

    public async Task<UserDto> RegisterAsync(RegisterDto dto)
    {
        if (!AllowedRoles.Contains(dto.Role))
            throw new BadRequestException("Role sirf Admin ya Teacher ho sakta hai");

        if (await _users.GetByEmailAsync(dto.Email) is not null)
            throw new ConflictException("Ye email pehle se registered hai");

        var user = new AppUser
        {
            Email = dto.Email,
            PasswordHash = _hasher.Hash(dto.Password),
            Role = dto.Role,
            IsActive = true
        };

        var created = await _users.AddAsync(user);
        return _mapper.Map<UserDto>(created);
    }

    private string CreateToken(AppUser user)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new("role", user.Role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
