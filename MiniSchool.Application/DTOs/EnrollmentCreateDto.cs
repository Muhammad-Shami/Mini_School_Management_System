using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class EnrollmentCreateDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Wrong StudentId make it right")]
        public int StudentId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Wrong ClassId make it right")]
        public int ClassId { get; set; }

        [Required(ErrorMessage = "Academic year is required (Example: 2026-2027)")]
        [MaxLength(20)]
        public string AcademicYear { get; set; } = "";
    }
}
