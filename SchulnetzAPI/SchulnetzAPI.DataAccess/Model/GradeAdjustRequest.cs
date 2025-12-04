using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;


[Table("GradeAdjustRequest")]

public class GradeAdjustRequest
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    public int StatusId { get; set; }

    [Required]
    public int SubjectAttendanceId { get; set; }

    [Required]
    public int GradeId { get; set; }


}
