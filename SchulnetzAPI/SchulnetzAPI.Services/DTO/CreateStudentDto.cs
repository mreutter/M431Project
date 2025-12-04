using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class CreateStudentDto
{
    
    [Required]
    public int ClassId { get; set; }
    [Required]
    [MaxLength(50)]
    public string Firstname { get; set; }
    [Required]
    [MaxLength(50)]
    public string Lastname { get; set; }

}
