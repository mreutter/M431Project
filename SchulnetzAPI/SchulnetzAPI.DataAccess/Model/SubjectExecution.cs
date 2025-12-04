using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;


[Table("SubjectExecution")]

public class SubjectExecution
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    public int TeacherId { get; set; }

    [Required]
    public int SubjectId { get; set; }

    public int? Year { get; set; }


}
