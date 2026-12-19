using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class StudentUpdateDto
    {
        [Required(ErrorMessage = "First name zaroori hai")]
        [MaxLength(50)]
        public string FirstName { get; set; } = "";

        [Required(ErrorMessage = "Last name zaroori hai")]
        [MaxLength(50)]
        public string LastName { get; set; } = "";

        [Required(ErrorMessage = "Guardian name zaroori hai")]
        [MaxLength(100)]
        public string GuardianName { get; set; } = "";

        [Required(ErrorMessage = "Guardian phone zaroori hai")]
        [MaxLength(20)]
        public string GuardianPhone { get; set; } = "";
    }
}
