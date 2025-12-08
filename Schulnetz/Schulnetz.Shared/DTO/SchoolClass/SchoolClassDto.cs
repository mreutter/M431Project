using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.SchoolClass;

public class SchoolClassDto
{
    
    [Required]
    [MaxLength(10)]
    public string Designation { get; set; }

}
