using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Domain.Entities
{
    public class SchoolClass
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }

        // One class can have multiple students enrolled.
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
