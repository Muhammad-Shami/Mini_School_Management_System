using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Interfaces
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(string email, string password);
    }
}
