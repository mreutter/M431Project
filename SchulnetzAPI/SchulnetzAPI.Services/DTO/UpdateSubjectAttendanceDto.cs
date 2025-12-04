using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class UpdateSubjectAttendanceDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    public int SubjectExecutionId { get; set; }

    [Required]
    public int StudentId { get; set; }

    public double ActualAverage { get; set; }

    public double AdjustedAverage { get; set; }


}
