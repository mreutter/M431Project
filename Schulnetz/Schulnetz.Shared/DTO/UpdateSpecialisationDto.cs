using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO;

public class UpdateSpecialisationDto
{
    
    [Required]
    [MaxLength(100)]
    public string Designation { get; set; }

}
