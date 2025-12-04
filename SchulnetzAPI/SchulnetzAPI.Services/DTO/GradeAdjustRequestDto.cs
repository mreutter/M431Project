using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class GradeAdjustRequestDto
{
    
    [Required]
    public int StatusId { get; set; }
    [Required]
    public int SubjectAttendanceId { get; set; }
    [Required]
    public int GradeId { get; set; }

}
