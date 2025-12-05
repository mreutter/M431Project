using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO;

public class UpdateSchoolClassDto
{
    
    [Required]
    [MaxLength(10)]
    public string Designation { get; set; }

}
