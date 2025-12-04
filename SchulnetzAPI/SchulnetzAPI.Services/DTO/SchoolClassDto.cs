using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class SchoolClassDto
{
    
    [Required]
    [MaxLength(10)]
    public string Designation { get; set; }

}
