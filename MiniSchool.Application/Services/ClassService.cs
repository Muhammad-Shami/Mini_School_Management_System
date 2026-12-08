using AutoMapper;
using MiniSchool.Application.Common;
using MiniSchool.Application.DTOs;
using MiniSchool.Application.Interfaces;
using MiniSchool.Domain.Entities;

namespace MiniSchool.Application.Services;

public class ClassService : IClassService
{
    private readonly IClassRepository _repository;
    private readonly IMapper _mapper;

    public ClassService(IClassRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<ClassDto>> GetAllAsync()
    {
        var classes = await _repository.GetAllAsync();
        return _mapper.Map<List<ClassDto>>(classes);
    }

    public async Task<ClassDto> GetByIdAsync(int id)
    {
        var schoolClass = await _repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Class {id} not found");
        return _mapper.Map<ClassDto>(schoolClass);
    }

    public async Task<ClassDto> CreateAsync(ClassCreateDto dto)
    {
        if (await _repository.NameExistsAsync(dto.Name))
            throw new ConflictException("A class with this name already exists");

        var schoolClass = _mapper.Map<SchoolClass>(dto);
        var created = await _repository.AddAsync(schoolClass);
        return _mapper.Map<ClassDto>(created);
    }

    public async Task DeleteAsync(int id)
    {
        var deleted = await _repository.DeleteAsync(id);
        if (!deleted)
            throw new NotFoundException($"Class {id} not found");
    }
}
