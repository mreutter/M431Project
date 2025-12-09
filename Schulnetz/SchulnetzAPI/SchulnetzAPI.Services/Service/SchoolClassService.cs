using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.SchoolClass;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class SchoolClassService : ISchoolClassService
{
    private readonly ISchoolClassRepository _schoolClassRepository;

    public SchoolClassService(ISchoolClassRepository schoolClassRepository)
    {
        _schoolClassRepository = schoolClassRepository;
    }

    private SchoolClassDto ToDto(SchoolClass schoolClass)
    {
        return new SchoolClassDto
        {
        Designation = schoolClass.Designation,

        };
    }

    private SchoolClass ToModel(CreateSchoolClassDto schoolClass)
    {
        return new SchoolClass
        {
        Designation = schoolClass.Designation,

        };
    }    

    /// <inheritdoc />

    public SchoolClassDto? GetSchoolClassById(int id)
    {
        SchoolClass? schoolClass = _schoolClassRepository.GetSchoolClassById(id);
        if (schoolClass == null) return null;
        SchoolClassDto schoolClassDto = ToDto(schoolClass);
        return schoolClassDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<SchoolClassDto> GetAllSchoolClasss()
    {
        return _schoolClassRepository.GetAllSchoolClasss().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddSchoolClass(CreateSchoolClassDto schoolClass)
    {
        SchoolClass createdSchoolClass = ToModel(schoolClass);
        _schoolClassRepository.AddSchoolClass(createdSchoolClass);
        return createdSchoolClass.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateSchoolClass(int id, UpdateSchoolClassDto schoolClass)
    {
        SchoolClass schoolClassToUpdate = _schoolClassRepository.GetSchoolClassById(id);
        if (schoolClassToUpdate == null) return false;
        //Conversion
        _schoolClassRepository.UpdateSchoolClass(schoolClassToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteSchoolClass(int id)
    {
        SchoolClass schoolClass = _schoolClassRepository.GetSchoolClassById(id);
        if (schoolClass == null) return false;
        _schoolClassRepository.DeleteSchoolClass(schoolClass);
        return true;
    }

}
