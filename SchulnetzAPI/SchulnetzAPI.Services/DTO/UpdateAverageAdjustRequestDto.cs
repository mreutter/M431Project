using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class UpdateAverageAdjustRequestDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    public int StatusId { get; set; }

    [Required]
    public int SubjectAttendanceId { get; set; }

    [Required]
    public double AdjustedAverage { get; set; }


}
