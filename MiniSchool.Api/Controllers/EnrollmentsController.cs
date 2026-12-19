using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Application.Services;

namespace MiniSchool.Api.Controllers
{
    [ApiController]
    [Route("api/enrollments")]
    [Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _enrollmentService;

        public EnrollmentsController(IEnrollmentService enrollmentService)
        {
            _enrollmentService = enrollmentService;
        }

        // Student ko class mein enroll karna
        [HttpPost]
        public async Task<ActionResult<ApiResponse<EnrollmentDto>>> Enroll([FromBody] EnrollmentCreateDto dto)
        {
            var data = await _enrollmentService.EnrollAsync(dto);
            return StatusCode(201, ApiResponse<EnrollmentDto>.Ok(data, "Student enrolled"));
        }

        // Kisi class ke saare students
        [HttpGet("class/{classId:int}")]
        public async Task<ActionResult<ApiResponse<List<EnrollmentDto>>>> GetByClass(int classId)
        {
            var data = await _enrollmentService.GetByClassAsync(classId);
            return Ok(ApiResponse<List<EnrollmentDto>>.Ok(data, "Class  students found"));
        }
    }
}
