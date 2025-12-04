using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class UpdateSchoolClassDto
{
    
    [Required]
    [MaxLength(10)]
    public string Designation { get; set; }

}
