using AutoMapper;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;

namespace MiniSchool.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly IMapper _mapper;

    public StudentService(IStudentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<StudentDto>> GetAllAsync(string? search)
    {
        var students = await _repository.SearchAsync(search);
        return _mapper.Map<List<StudentDto>>(students);
    }

    public async Task<StudentDto> GetByIdAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Student {id} not found");
        return _mapper.Map<StudentDto>(student);
    }

    public async Task<StudentDto> CreateAsync(StudentCreateDto dto)
    {
        if (await _repository.AdmissionNoExistsAsync(dto.AdmissionNo))
            throw new ConflictException("A student with this admission number already exists");

        var student = _mapper.Map<Student>(dto);
        student.IsActive = true;

        var created = await _repository.AddAsync(student);
        return _mapper.Map<StudentDto>(created);
    }

    public async Task<StudentDto> UpdateAsync(int id, StudentUpdateDto dto)
    {
        var student = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Student {id} not found ");

        _mapper.Map(dto, student);   // dto ka data purane student object mein utar jata hai
        await _repository.UpdateAsync(student);
        return _mapper.Map<StudentDto>(student);
    }

    // Soft delete: record database se nahi mitta, bas IsActive = false ho jata hai.
    public async Task DeleteAsync(int id)
    {
        var student = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Student {id} not found");

        student.IsActive = false;
        await _repository.UpdateAsync(student);
    }
}
