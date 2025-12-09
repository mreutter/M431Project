using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Schulnetz.Shared.DTO.Department;
using SchulnetzAPI.Services.Service;
using SchulnetzAPI.Services.Service.Abstract; //Custom Folder name

namespace SchulnetzAPI.WebAPI.Controllers; //Custom Path

[Route("api/[controller]")] //Custom Route
[ApiController]
/*[Authorize]*/
public class Department : ControllerBase
{
    private readonly IDepartmentService _departmentService;
    /// <summary>
    /// Constructor to enable the dependency injection of <see cref="DepartmentService"/>.
    /// </summary>
    /// <param name="departmentService">The reference to the DepartmentService.</param>
    public Department(IDepartmentService departmentService)
    {
        _departmentService = departmentService;
    }

    //Comments for all crud
    [HttpGet("{id}")]
    public ActionResult<DepartmentDto?> GetDepartmentById(int id)
    {
        DepartmentDto? departmentService = _departmentService.GetDepartmentById(id);
        return departmentService == null ? NotFound() : Ok(departmentService);
    }


    [HttpGet]
    public ActionResult<IEnumerable<DepartmentDto>> GetAllDepartments()
    {
        return Ok(_departmentService.GetAllDepartments());
    }


    [HttpPost]
    public ActionResult AddDepartment(CreateDepartmentDto department) //Should return the created?
    {
        int id = _departmentService.AddDepartment(department);
        return CreatedAtAction(nameof(GetDepartmentById), new { id }, id);
    }


    [HttpPut] //Id in query here?
    public ActionResult UpdateDepartment(int id, UpdateDepartmentDto department)
    {
        return _departmentService.UpdateDepartment(id, department) ? NoContent() : NotFound();
    }


    [HttpDelete]
    public ActionResult DeleteDepartment(int id)
    {
        return _departmentService.DeleteDepartment(id) ? NoContent() : NotFound();
    }

}
