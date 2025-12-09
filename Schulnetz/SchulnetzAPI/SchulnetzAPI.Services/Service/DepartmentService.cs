using SchulnetzAPI.DataAccess.Model;
using Schulnetz.Shared.DTO.Department;
using SchulnetzAPI.DataAccess.Repository.Abstract;
using SchulnetzAPI.Services.Service.Abstract;

namespace SchulnetzAPI.Services.Service;

public class DepartmentService : IDepartmentService
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentService(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    private DepartmentDto ToDto(Department department)
    {
        return new DepartmentDto
        {
        Designation = department.Designation,

        };
    }

    private Department ToModel(CreateDepartmentDto department)
    {
        return new Department
        {
        Designation = department.Designation,

        };
    }    

    /// <inheritdoc />

    public DepartmentDto? GetDepartmentById(int id)
    {
        Department? department = _departmentRepository.GetDepartmentById(id);
        if (department == null) return null;
        DepartmentDto departmentDto = ToDto(department);
        return departmentDto;
    }
    

    /// <inheritdoc />

    public IEnumerable<DepartmentDto> GetAllDepartments()
    {
        return _departmentRepository.GetAllDepartments().Select(x => ToDto(x));
    }
    

    /// <inheritdoc />

    public int AddDepartment(CreateDepartmentDto department)
    {
        Department createdDepartment = ToModel(department);
        _departmentRepository.AddDepartment(createdDepartment);
        return createdDepartment.Id;
    }
    

    /// <inheritdoc />

    public bool UpdateDepartment(int id, UpdateDepartmentDto department)
    {
        Department departmentToUpdate = _departmentRepository.GetDepartmentById(id);
        if (departmentToUpdate == null) return false;
        //Conversion
        _departmentRepository.UpdateDepartment(departmentToUpdate);
        return true;
    }
    

    /// <inheritdoc />

    public bool DeleteDepartment(int id)
    {
        Department department = _departmentRepository.GetDepartmentById(id);
        if (department == null) return false;
        _departmentRepository.DeleteDepartment(department);
        return true;
    }

}
