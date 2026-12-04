using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class StudentUpdateDto
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public string GuardianName { get; set; } = "";
        public string GuardianPhone { get; set; } = "";
    }
}
