using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class StudentCreateDto
    {
        public string AdmissionNo { get; set; } = "";
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public DateOnly DateOfBirth { get; set; }
        public string GuardianName { get; set; } = "";
        public string GuardianPhone { get; set; } = "";
    }
}
