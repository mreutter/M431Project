using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.Teacher;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _teacherRepository;

    public TeacherService(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    private TeacherDto ToDto(Teacher teacher)
    {
        return new TeacherDto
        {
        VicePrincipalId = teacher.VicePrincipalId,
        SecondaryVicePrincipal = teacher.SecondaryVicePrincipal,
        SpecialisationId = teacher.SpecialisationId,
        Firstname = teacher.Firstname,
        Lastname = teacher.Lastname,
        Email = teacher.Email,

        };
    }

    private Teacher ToModel(CreateTeacherDto teacher)
    {
        return new Teacher
        {
        VicePrincipalId = teacher.VicePrincipalId,
        SecondaryVicePrincipal = teacher.SecondaryVicePrincipal,
        SpecialisationId = teacher.SpecialisationId,
        Firstname = teacher.Firstname,
        Lastname = teacher.Lastname,
        Email = teacher.Email,

        };
    }    

    /// <inheritdoc />

    public TeacherDto? GetTeacherById(int id)
    {
        Teacher? teacher = _teacherRepository.GetTeacherById(id);
        if (teacher == null) return null;
        TeacherDto teacherDto = ToDto(teacher);
        return teacherDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<TeacherDto> GetAllTeachers()
    {
        return _teacherRepository.GetAllTeachers().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddTeacher(CreateTeacherDto teacher)
    {
        Teacher createdTeacher = ToModel(teacher);
        _teacherRepository.AddTeacher(createdTeacher);
        return createdTeacher.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateTeacher(int id, UpdateTeacherDto teacher)
    {
        Teacher teacherToUpdate = _teacherRepository.GetTeacherById(id);
        if (teacherToUpdate == null) return false;
        //Conversion
        _teacherRepository.UpdateTeacher(teacherToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteTeacher(int id)
    {
        Teacher teacher = _teacherRepository.GetTeacherById(id);
        if (teacher == null) return false;
        _teacherRepository.DeleteTeacher(teacher);
        return true;
    }

}
