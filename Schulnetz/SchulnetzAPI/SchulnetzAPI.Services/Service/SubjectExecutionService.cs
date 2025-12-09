using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.SubjectExecution;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class SubjectExecutionService : ISubjectExecutionService
{
    private readonly ISubjectExecutionRepository _subjectExecutionRepository;

    public SubjectExecutionService(ISubjectExecutionRepository subjectExecutionRepository)
    {
        _subjectExecutionRepository = subjectExecutionRepository;
    }

    private SubjectExecutionDto ToDto(SubjectExecution subjectExecution)
    {
        return new SubjectExecutionDto
        {
        TeacherId = subjectExecution.TeacherId,
        SubjectId = subjectExecution.SubjectId,
        Year = subjectExecution.Year,

        };
    }

    private SubjectExecution ToModel(CreateSubjectExecutionDto subjectExecution)
    {
        return new SubjectExecution
        {
        TeacherId = subjectExecution.TeacherId,
        SubjectId = subjectExecution.SubjectId,
        Year = subjectExecution.Year,

        };
    }    

    /// <inheritdoc />

    public SubjectExecutionDto? GetSubjectExecutionById(int id)
    {
        SubjectExecution? subjectExecution = _subjectExecutionRepository.GetSubjectExecutionById(id);
        if (subjectExecution == null) return null;
        SubjectExecutionDto subjectExecutionDto = ToDto(subjectExecution);
        return subjectExecutionDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<SubjectExecutionDto> GetAllSubjectExecutions()
    {
        return _subjectExecutionRepository.GetAllSubjectExecutions().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddSubjectExecution(CreateSubjectExecutionDto subjectExecution)
    {
        SubjectExecution createdSubjectExecution = ToModel(subjectExecution);
        _subjectExecutionRepository.AddSubjectExecution(createdSubjectExecution);
        return createdSubjectExecution.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateSubjectExecution(int id, UpdateSubjectExecutionDto subjectExecution)
    {
        SubjectExecution subjectExecutionToUpdate = _subjectExecutionRepository.GetSubjectExecutionById(id);
        if (subjectExecutionToUpdate == null) return false;
        //Conversion
        _subjectExecutionRepository.UpdateSubjectExecution(subjectExecutionToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteSubjectExecution(int id)
    {
        SubjectExecution subjectExecution = _subjectExecutionRepository.GetSubjectExecutionById(id);
        if (subjectExecution == null) return false;
        _subjectExecutionRepository.DeleteSubjectExecution(subjectExecution);
        return true;
    }

    public IEnumerable<SubjectExecutionDto> GetSubjectExecutionsByTeacherId(int id)
    {
        return _subjectExecutionRepository.GetSubjectExecutionsByTeacherId(id).Select(x => ToDto(x));
    }
}
