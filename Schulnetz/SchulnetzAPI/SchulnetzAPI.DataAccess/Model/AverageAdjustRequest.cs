using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;


[Table("AverageAdjustRequest")]

public class AverageAdjustRequest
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
