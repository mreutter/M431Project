using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;


[Table("SubjectAttendance")]

public class SubjectAttendance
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
