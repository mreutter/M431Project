using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class UpdateSpecialisationDto
{
    
    [Required]
    [MaxLength(100)]
    public string Designation { get; set; }

}
