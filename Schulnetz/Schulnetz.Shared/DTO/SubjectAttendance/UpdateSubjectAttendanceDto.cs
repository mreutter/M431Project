using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.SubjectAttendance;

public class UpdateSubjectAttendanceDto
{
    
    [Required]
    public int SubjectExecutionId { get; set; }
    [Required]
    public int StudentId { get; set; }
    public double ActualAverage { get; set; }
    public double AdjustedAverage { get; set; }

}
