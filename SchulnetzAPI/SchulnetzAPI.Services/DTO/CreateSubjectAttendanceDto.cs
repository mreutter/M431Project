using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class CreateSubjectAttendanceDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    public int SubjectExecutionId { get; set; }

    [Required]
    public int StudentId { get; set; }

    public string ActualAverage { get; set; }

    public string AdjustedAverage { get; set; }


}
