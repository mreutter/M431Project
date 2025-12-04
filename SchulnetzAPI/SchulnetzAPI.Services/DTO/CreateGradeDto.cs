using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class CreateGradeDto
{
    [Required]
    [Key]
    public int Id { get; set; }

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
