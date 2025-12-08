using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Student;

public class UpdateStudentDto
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
