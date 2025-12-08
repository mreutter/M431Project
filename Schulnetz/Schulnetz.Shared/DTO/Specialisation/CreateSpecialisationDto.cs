using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Specialisation;

public class CreateSpecialisationDto
{
    
    [Required]
    [MaxLength(100)]
    public string Designation { get; set; }

}
