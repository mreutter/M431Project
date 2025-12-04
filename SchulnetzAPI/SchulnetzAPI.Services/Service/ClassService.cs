using SchulnetzAPI.DataAccess.Model;
using SchulnetzAPI.DataAccess.Repository;
using SchulnetzAPI.Services.DTO;

namespace SchulnetzAPI.Services.Service;

public class ClassService : IClassService
{
    private readonly IClassRepository _classRepository;

    public ClassService(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    private ClassDto ToDto(Class class)
    {
        return new ClassDto
        {
            //Conversion to Dto
        };
    }

    private Class ToModel(ClassDto class)
    {
        return new Class
        {
            //Conversion to Model
        };
    }    

    /// <inheritdoc />

    public ClassDto? GetClassById(int id)
    {
        Class? class = _classRepository.GetClassById(id);
        if (class == null) return null;
        ClassDto classDto = ToDto(class);
        return classDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<ClassDto> GetAllClasss()
    {
        return _classRepository.GetAllClasss().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddClass(CreateClassDto class)
    {
        Class createdClass = ToModel(class);
        _classRepository.AddClass(createdClass);
        return createdClass.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateClass(int id, UpdateClassDto class)
    {
        Class classToUpdate = _classRepository.GetClassById(id);
        if (classToUpdate == null) return false;
        //Conversion
        _classRepository.UpdateClass(classToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteClass(int id)
    {
        Class class = _classRepository.GetClassById(id);
        if (class == null) return false;
        _classRepository.DeleteClass(class);
        return true;
    }

}
