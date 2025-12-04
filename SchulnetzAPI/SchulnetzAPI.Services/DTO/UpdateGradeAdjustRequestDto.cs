using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class UpdateGradeAdjustRequestDto
{
    
    [Required]
    public int StatusId { get; set; }
    [Required]
    public int SubjectAttendanceId { get; set; }
    [Required]
    public int GradeId { get; set; }

}
