using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class UpdateGradeDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    public int ExamId { get; set; }

    [Required]
    public int SubjectAttendanceId { get; set; }

    [Required]
    public string Grade { get; set; }

    [Required]
    public DateOnly DateOfCompletion { get; set; }

    [Required]
    public int MissedDateCount { get; set; }


}
