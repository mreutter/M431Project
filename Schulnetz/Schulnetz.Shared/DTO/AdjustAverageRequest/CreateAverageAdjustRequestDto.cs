using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.AdjustAverageRequest;

public class CreateAverageAdjustRequestDto
{
    
    [Required]
    public int StatusId { get; set; }
    [Required]
    public int SubjectAttendanceId { get; set; }
    [Required]
    public double AdjustedAverage { get; set; }

}
