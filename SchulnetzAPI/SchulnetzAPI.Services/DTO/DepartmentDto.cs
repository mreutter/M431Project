using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class DepartmentDto
{
    
    [Required]
    [MaxLength(100)]
    public string Designation { get; set; }

}
