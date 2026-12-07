using MiniSchool.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Domain.Entities
{
    public class Attendance
    {
        public int Id { get; set; }
        public int EnrollmentId { get; set; }
        public DateOnly Date { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Remarks { get; set; }

        //Attendance is linked to a specific enrollment,
        //which in turn links to a student and a class providing complete record access.
        //attendance.Enrollment.Student.FirstName
        public Enrollment Enrollment { get; set; } = null!;
    }
}
