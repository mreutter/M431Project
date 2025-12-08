using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Grade;

public class UpdateGradeDto
{
    
    [Required]
    public int ExamId { get; set; }
    [Required]
    public int SubjectAttendanceId { get; set; }
    [Required]
    public double GradeValue { get; set; }
    [Required]
    public DateOnly DateOfCompletion { get; set; }
    [Required]
    public int MissedDateCount { get; set; }

}
