using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO;

public class SubjectAttendanceDto
{
    
    [Required]
    public int SubjectExecutionId { get; set; }
    [Required]
    public int StudentId { get; set; }
    public double ActualAverage { get; set; }
    public double AdjustedAverage { get; set; }

}
