using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO;

public class CreateGradeAdjustRequestDto
{
    
    [Required]
    public int StatusId { get; set; }
    [Required]
    public int SubjectAttendanceId { get; set; }
    [Required]
    public int GradeId { get; set; }

}
