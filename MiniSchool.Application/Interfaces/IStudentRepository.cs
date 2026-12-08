using MiniSchool.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniSchool.Application.Interfaces
{
    
    //Generic CRUD + sirf Student ke apne kaam (search, admission number check).
     public interface IStudentRepository : IGenericRepository<Student>
    {
        // Name ya admission number se dhoondna. search khali ho to sab students.
        Task<List<Student>> SearchAsync(string? search);

        Task<bool> AdmissionNoExistsAsync(string admissionNo);
    }
}
