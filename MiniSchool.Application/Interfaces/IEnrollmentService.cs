using MiniSchool.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> EnrollAsync(EnrollmentCreateDto dto);
        Task<List<EnrollmentDto>> GetByClassAsync(int classId);
    }
}
