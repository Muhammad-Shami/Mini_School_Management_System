using MiniSchool.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class AttendanceMarkDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "EnrollmentId sahi likho")]
        public int EnrollmentId { get; set; }

        public DateOnly Date { get; set; }

        // <summary>1 = Present, 2 = Absent, 3 = Late</summary>
        [EnumDataType(typeof(AttendanceStatus), ErrorMessage = "Status 1, 2 ya 3 hona chahiye")]
        public AttendanceStatus Status { get; set; }

        [MaxLength(200)]
        public string? Remarks { get; set; }
    }
}
