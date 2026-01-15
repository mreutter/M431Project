using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;


[Table("Subject")]

public class Subject
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }


}
