using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Domain.Entities
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public string AcademicYear { get; set; } = "";
        public DateOnly EnrolledOn { get; set; }
        public bool IsActive { get; set; } = true;

        // Student and Class is basically provifing complete information about the Student and Class respectively in form of object.
        public Student Student { get; set; } = null!;
        public SchoolClass Class { get; set; } = null!;
        public List<Attendance> Attendances { get; set; } = new();
    }
}
