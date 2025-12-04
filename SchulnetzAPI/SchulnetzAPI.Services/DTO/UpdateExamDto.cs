using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class UpdateExamDto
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
