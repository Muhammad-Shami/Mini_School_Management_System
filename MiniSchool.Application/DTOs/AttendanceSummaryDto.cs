using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class AttendanceSummaryDto
    {
        public int StudentId { get; set; }
        public string AdmissionNo { get; set; } = "";
        public string StudentName { get; set; } = "";
        public int PresentDays { get; set; }
        public int AbsentDays { get; set; }
        public int LateDays { get; set; }
        public int TotalMarkedDays { get; set; }
        public decimal AttendancePercentage { get; set; }
    }
}
