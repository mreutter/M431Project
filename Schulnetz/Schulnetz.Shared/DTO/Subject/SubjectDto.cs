using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Subject;

public class SubjectDto
{
    
    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }

}
