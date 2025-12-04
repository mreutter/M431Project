using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class UpdateStatusDto
{
    
    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }

}
