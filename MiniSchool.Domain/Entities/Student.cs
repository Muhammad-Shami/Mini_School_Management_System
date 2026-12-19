using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Domain.Entities
{
    public class Student
    {
        public int Id { get; set; }
        public string AdmissionNo { get; set; } = ""; 
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public DateOnly DateOfBirth { get; set; }
        public string GuardianName { get; set; } = "";
        public string GuardianPhone { get; set; } = "";
        public bool IsActive { get; set; } = true;

        // One student can be enrolled in multiple courses/classes.
        public List<Enrollment> Enrollments { get; set; } = new(); // Navigation property for enrollments
    }
}
