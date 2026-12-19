using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class EnrollmentDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public int ClassId { get; set; }
        public string ClassName { get; set; } = "";
        public string AcademicYear { get; set; } = "";
        public DateOnly EnrolledOn { get; set; }
        public bool IsActive { get; set; }
    }
}
