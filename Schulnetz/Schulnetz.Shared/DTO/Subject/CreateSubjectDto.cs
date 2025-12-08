using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Subject;

public class CreateSubjectDto
{
    
    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }

}
