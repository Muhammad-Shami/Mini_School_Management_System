using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Domain.Entities
{
    public class AppUser
    {
        public int Id { get; set; }
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string Role { get; set; } = "Teacher";
        public bool IsActive { get; set; } = true;
    }
}
