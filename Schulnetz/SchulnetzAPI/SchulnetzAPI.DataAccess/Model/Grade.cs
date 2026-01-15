using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;


[Table("Grade")]

public class Grade
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    public int ExamId { get; set; }

    [Required]
    public int SubjectAttendanceId { get; set; }

    [Column("Grade")]
    [Required]
    public double GradeValue { get; set; }

    [Required]
    public DateOnly DateOfCompletion { get; set; }

    [Required]
    public int MissedDateCount { get; set; }


}
