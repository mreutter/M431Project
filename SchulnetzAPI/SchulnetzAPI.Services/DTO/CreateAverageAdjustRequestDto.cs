using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class CreateAverageAdjustRequestDto
{
    
    [Required]
    public int StatusId { get; set; }
    [Required]
    public int SubjectAttendanceId { get; set; }
    [Required]
    public double AdjustedAverage { get; set; }

}
