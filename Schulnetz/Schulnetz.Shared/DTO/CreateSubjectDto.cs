using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO;

public class CreateSubjectDto
{
    
    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }

}
