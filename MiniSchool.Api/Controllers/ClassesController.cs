using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Application.Services;

namespace MiniSchool.Api.Controllers
{
    [ApiController]
    [Route("api/classes")]
    [Authorize]
    public class ClassesController : ControllerBase
    {
        private readonly IClassService _classService;

        public ClassesController(IClassService classService)
        {
            _classService = classService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<ClassDto>>>> GetAll()
        {
            var data = await _classService.GetAllAsync();
            return Ok(ApiResponse<List<ClassDto>>.Ok(data, "Classes found"));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<ClassDto>>> GetById(int id)
        {
            var data = await _classService.GetByIdAsync(id);
            return Ok(ApiResponse<ClassDto>.Ok(data, "Class found"));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ApiResponse<ClassDto>>> Create([FromBody] ClassCreateDto dto)
        {
            var data = await _classService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = data.Id },
                ApiResponse<ClassDto>.Ok(data, "Class made"));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:int}")]
        public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
        {
            await _classService.DeleteAsync(id);
            return Ok(ApiResponse<object>.Ok(new { }, "Class deleted"));
        }
    }
}