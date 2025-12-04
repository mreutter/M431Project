using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;


[Table("Exam")]

public class Exam
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    public int SubjectExecutionId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Designation { get; set; }

    [MaxLength(255)]
    public string Description { get; set; }

    [Required]
    public string Weight { get; set; }


}
