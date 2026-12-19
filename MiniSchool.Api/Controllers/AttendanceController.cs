using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Application.Services;

namespace MiniSchool.Api.Controllers
{
    [ApiController]
    [Route("api/attendance")]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService _attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            _attendanceService = attendanceService;
        }

        // Attendance lagana
        [HttpPost]
        public async Task<ActionResult<ApiResponse<AttendanceDto>>> Mark([FromBody] AttendanceMarkDto dto)
        {
            var data = await _attendanceService.MarkAsync(dto);
            return StatusCode(201, ApiResponse<AttendanceDto>.Ok(data, "Attendance marked"));
        }

        // Ek student (enrollment) ki saari attendance
        [HttpGet("enrollment/{enrollmentId:int}")]
        public async Task<ActionResult<ApiResponse<List<AttendanceDto>>>> GetByEnrollment(int enrollmentId)
        {
            var data = await _attendanceService.GetByEnrollmentAsync(enrollmentId);
            return Ok(ApiResponse<List<AttendanceDto>>.Ok(data, "Attendance found"));
        }

        // GET api/attendance/summary?classId=1&year=2026&month=12  (stored procedure se)
        [HttpGet("summary")]
        public async Task<ActionResult<ApiResponse<List<AttendanceSummaryDto>>>> Summary(
            [FromQuery] int classId, [FromQuery] int year, [FromQuery] int month)
        {
            var data = await _attendanceService.GetMonthlySummaryAsync(classId, year, month);
            return Ok(ApiResponse<List<AttendanceSummaryDto>>.Ok(data, "Monthly summary found"));
        }
    }
}