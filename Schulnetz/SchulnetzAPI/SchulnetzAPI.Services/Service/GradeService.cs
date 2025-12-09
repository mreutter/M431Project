using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.Grade;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class GradeService : IGradeService
{
    private readonly IGradeRepository _gradeRepository;

    public GradeService(IGradeRepository gradeRepository)
    {
        _gradeRepository = gradeRepository;
    }

    private GradeDto ToDto(Grade grade)
    {
        return new GradeDto
        {
        ExamId = grade.ExamId,
        SubjectAttendanceId = grade.SubjectAttendanceId,
        GradeValue = grade.GradeValue,
        DateOfCompletion = grade.DateOfCompletion,
        MissedDateCount = grade.MissedDateCount,

        };
    }

    private Grade ToModel(CreateGradeDto grade)
    {
        return new Grade
        {
        ExamId = grade.ExamId,
        SubjectAttendanceId = grade.SubjectAttendanceId,
        GradeValue = grade.GradeValue,
        DateOfCompletion = grade.DateOfCompletion,
        MissedDateCount = grade.MissedDateCount,

        };
    }    

    /// <inheritdoc />

    public GradeDto? GetGradeById(int id)
    {
        Grade? grade = _gradeRepository.GetGradeById(id);
        if (grade == null) return null;
        GradeDto gradeDto = ToDto(grade);
        return gradeDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<GradeDto> GetAllGrades()
    {
        return _gradeRepository.GetAllGrades().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddGrade(CreateGradeDto grade)
    {
        Grade createdGrade = ToModel(grade);
        _gradeRepository.AddGrade(createdGrade);
        return createdGrade.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateGrade(int id, UpdateGradeDto grade)
    {
        Grade gradeToUpdate = _gradeRepository.GetGradeById(id);
        if (gradeToUpdate == null) return false;
        //Conversion
        _gradeRepository.UpdateGrade(gradeToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteGrade(int id)
    {
        Grade grade = _gradeRepository.GetGradeById(id);
        if (grade == null) return false;
        _gradeRepository.DeleteGrade(grade);
        return true;
    }

}
