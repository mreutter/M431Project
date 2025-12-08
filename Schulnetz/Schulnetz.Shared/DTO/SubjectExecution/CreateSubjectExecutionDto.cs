using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.SubjectExecution;

public class CreateSubjectExecutionDto
{
    
    [Required]
    public int TeacherId { get; set; }
    [Required]
    public int SubjectId { get; set; }
    public int? Year { get; set; }

}
