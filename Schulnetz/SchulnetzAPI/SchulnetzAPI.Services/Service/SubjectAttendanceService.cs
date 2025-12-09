using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.SubjectAttendance;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class SubjectAttendanceService : ISubjectAttendanceService
{
    private readonly ISubjectAttendanceRepository _subjectAttendanceRepository;

    public SubjectAttendanceService(ISubjectAttendanceRepository subjectAttendanceRepository)
    {
        _subjectAttendanceRepository = subjectAttendanceRepository;
    }

    private SubjectAttendanceDto ToDto(SubjectAttendance subjectAttendance)
    {
        return new SubjectAttendanceDto
        {
        SubjectExecutionId = subjectAttendance.SubjectExecutionId,
        StudentId = subjectAttendance.StudentId,
        ActualAverage = subjectAttendance.ActualAverage,
        AdjustedAverage = subjectAttendance.AdjustedAverage,

        };
    }

    private SubjectAttendance ToModel(CreateSubjectAttendanceDto subjectAttendance)
    {
        return new SubjectAttendance
        {
        SubjectExecutionId = subjectAttendance.SubjectExecutionId,
        StudentId = subjectAttendance.StudentId,
        ActualAverage = subjectAttendance.ActualAverage,
        AdjustedAverage = subjectAttendance.AdjustedAverage,

        };
    }    

    /// <inheritdoc />

    public SubjectAttendanceDto? GetSubjectAttendanceById(int id)
    {
        SubjectAttendance? subjectAttendance = _subjectAttendanceRepository.GetSubjectAttendanceById(id);
        if (subjectAttendance == null) return null;
        SubjectAttendanceDto subjectAttendanceDto = ToDto(subjectAttendance);
        return subjectAttendanceDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<SubjectAttendanceDto> GetAllSubjectAttendances()
    {
        return _subjectAttendanceRepository.GetAllSubjectAttendances().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddSubjectAttendance(CreateSubjectAttendanceDto subjectAttendance)
    {
        SubjectAttendance createdSubjectAttendance = ToModel(subjectAttendance);
        _subjectAttendanceRepository.AddSubjectAttendance(createdSubjectAttendance);
        return createdSubjectAttendance.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateSubjectAttendance(int id, UpdateSubjectAttendanceDto subjectAttendance)
    {
        SubjectAttendance subjectAttendanceToUpdate = _subjectAttendanceRepository.GetSubjectAttendanceById(id);
        if (subjectAttendanceToUpdate == null) return false;
        //Conversion
        _subjectAttendanceRepository.UpdateSubjectAttendance(subjectAttendanceToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteSubjectAttendance(int id)
    {
        SubjectAttendance subjectAttendance = _subjectAttendanceRepository.GetSubjectAttendanceById(id);
        if (subjectAttendance == null) return false;
        _subjectAttendanceRepository.DeleteSubjectAttendance(subjectAttendance);
        return true;
    }

}
