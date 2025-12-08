using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Exam;

public class CreateExamDto
{
    
    [Required]
    public int SubjectExecutionId { get; set; }
    [Required]
    [MaxLength(100)]
    public string Designation { get; set; }
    [MaxLength(255)]
    public string Description { get; set; }
    [Required]
    public double Weight { get; set; }

}
