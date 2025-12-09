using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.Subject;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class SubjectService : ISubjectService
{
    private readonly ISubjectRepository _subjectRepository;

    public SubjectService(ISubjectRepository subjectRepository)
    {
        _subjectRepository = subjectRepository;
    }

    private SubjectDto ToDto(Subject subject)
    {
        return new SubjectDto
        {
        Designation = subject.Designation,

        };
    }

    private Subject ToModel(CreateSubjectDto subject)
    {
        return new Subject
        {
        Designation = subject.Designation,

        };
    }    

    /// <inheritdoc />

    public SubjectDto? GetSubjectById(int id)
    {
        Subject? subject = _subjectRepository.GetSubjectById(id);
        if (subject == null) return null;
        SubjectDto subjectDto = ToDto(subject);
        return subjectDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<SubjectDto> GetAllSubjects()
    {
        return _subjectRepository.GetAllSubjects().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddSubject(CreateSubjectDto subject)
    {
        Subject createdSubject = ToModel(subject);
        _subjectRepository.AddSubject(createdSubject);
        return createdSubject.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateSubject(int id, UpdateSubjectDto subject)
    {
        Subject subjectToUpdate = _subjectRepository.GetSubjectById(id);
        if (subjectToUpdate == null) return false;
        //Conversion
        _subjectRepository.UpdateSubject(subjectToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteSubject(int id)
    {
        Subject subject = _subjectRepository.GetSubjectById(id);
        if (subject == null) return false;
        _subjectRepository.DeleteSubject(subject);
        return true;
    }

}
