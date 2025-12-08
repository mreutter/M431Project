using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.SubjectAttendance;

public class CreateSubjectAttendanceDto
{
    
    [Required]
    public int SubjectExecutionId { get; set; }
    [Required]
    public int StudentId { get; set; }
    public double ActualAverage { get; set; }
    public double AdjustedAverage { get; set; }

}
