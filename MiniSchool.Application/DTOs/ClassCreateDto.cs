using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MiniSchool.Application.DTOs
{
    public class ClassCreateDto
    {
        [Required(ErrorMessage = "Class Name is required")]
        [MaxLength(50)]
        public string Name { get; set; } = "";

        [MaxLength(200)]
        public string? Description { get; set; }
    }
}
