using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Application.Services;

namespace MiniSchool.Api.Controllers
{
    [ApiController]
    [Route("api/students")]
    [Authorize]   // login zaroori (Admin ya Teacher)
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET api/students?search=ali
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<StudentDto>>>> GetAll([FromQuery] string? search)
        {
            var data = await _studentService.GetAllAsync(search);
            return Ok(ApiResponse<List<StudentDto>>.Ok(data, "Students found"));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<StudentDto>>> GetById(int id)
        {
            var data = await _studentService.GetByIdAsync(id);
            return Ok(ApiResponse<StudentDto>.Ok(data, "Student found"));
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<StudentDto>>> Create([FromBody] StudentCreateDto dto)
        {
            var data = await _studentService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = data.Id },
                ApiResponse<StudentDto>.Ok(data, "Student created"));
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ApiResponse<StudentDto>>> Update(int id, [FromBody] StudentUpdateDto dto)
        {
            var data = await _studentService.UpdateAsync(id, dto);
            return Ok(ApiResponse<StudentDto>.Ok(data, "Student updated"));
        }

        // Sirf Admin delete kar sakta hai
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            await _studentService.DeleteAsync(id);
            return Ok(ApiResponse<object>.Ok(new { }, "Student deactivated successfully"));
        }
    }
}
