using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class StudentDto
    {

        public int Id { get; set; }
        public string AdmissionNo { get; set; } = "";
        public string FullName { get; set; } = "";
        public DateOnly DateOfBirth { get; set; }
        public string GuardianName { get; set; } = "";
        public string GuardianPhone { get; set; } = "";
        public bool IsActive { get; set; }
    }
}
