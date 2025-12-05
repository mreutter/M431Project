using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO;

public class UpdateDepartmentDto
{
    
    [Required]
    [MaxLength(100)]
    public string Designation { get; set; }

}
