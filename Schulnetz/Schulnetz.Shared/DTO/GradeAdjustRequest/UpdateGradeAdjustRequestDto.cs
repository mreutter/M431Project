using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.GradeAdjustRequest;

public class UpdateGradeAdjustRequestDto
{
    
    [Required]
    public int StatusId { get; set; }
    [Required]
    public int SubjectAttendanceId { get; set; }
    [Required]
    public int GradeId { get; set; }

}
