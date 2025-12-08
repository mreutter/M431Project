using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Department;

public class CreateDepartmentDto
{
    
    [Required]
    [MaxLength(100)]
    public string Designation { get; set; }

}
