using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class StudentCreateDto
    {
        [Required(ErrorMessage = "Admission number is required")]
        [MaxLength(20)]
        public string AdmissionNo { get; set; } = "";

        [Required(ErrorMessage = "First name is required")]
        [MaxLength(50)]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Last name is required")]
        [MaxLength(50)]
        public string LastName { get; set; } = "";

        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Guardian name is required")]
        [MaxLength(100)]
        public string GuardianName { get; set; } = "";

        [Required(ErrorMessage = "Guardian phone is required")]
        [MaxLength(20)]
        public string GuardianPhone { get; set; } = "";
    }
}
