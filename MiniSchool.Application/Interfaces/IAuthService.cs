using MiniSchool.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Services
{
    public interface IAuthService
    {
        // Email/password sahi ho to JWT token wapas, warna null.
        Task<string?> LoginAsync(string email, string password);

        // Naya user banata hai (sirf Admin kar sakta hai).
        Task<UserDto> RegisterAsync(RegisterDto dto);
    }
}
