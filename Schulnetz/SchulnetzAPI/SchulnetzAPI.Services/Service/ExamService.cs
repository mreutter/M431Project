using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.Exam;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class ExamService : IExamService
{
    private readonly IExamRepository _examRepository;

    public ExamService(IExamRepository examRepository)
    {
        _examRepository = examRepository;
    }

    private ExamDto ToDto(Exam exam)
    {
        return new ExamDto
        {
        SubjectExecutionId = exam.SubjectExecutionId,
        Designation = exam.Designation,
        Description = exam.Description,
        Weight = exam.Weight,

        };
    }

    private Exam ToModel(CreateExamDto exam)
    {
        return new Exam
        {
        SubjectExecutionId = exam.SubjectExecutionId,
        Designation = exam.Designation,
        Description = exam.Description,
        Weight = exam.Weight,

        };
    }    

    /// <inheritdoc />

    public ExamDto? GetExamById(int id)
    {
        Exam? exam = _examRepository.GetExamById(id);
        if (exam == null) return null;
        ExamDto examDto = ToDto(exam);
        return examDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<ExamDto> GetAllExams()
    {
        return _examRepository.GetAllExams().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddExam(CreateExamDto exam)
    {
        Exam createdExam = ToModel(exam);
        _examRepository.AddExam(createdExam);
        return createdExam.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateExam(int id, UpdateExamDto exam)
    {
        Exam examToUpdate = _examRepository.GetExamById(id);
        if (examToUpdate == null) return false;
        //Conversion
        _examRepository.UpdateExam(examToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteExam(int id)
    {
        Exam exam = _examRepository.GetExamById(id);
        if (exam == null) return false;
        _examRepository.DeleteExam(exam);
        return true;
    }

}
