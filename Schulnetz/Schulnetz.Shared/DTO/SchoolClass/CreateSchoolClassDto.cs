using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.SchoolClass;

public class CreateSchoolClassDto
{
    
    [Required]
    [MaxLength(10)]
    public string Designation { get; set; }

}
