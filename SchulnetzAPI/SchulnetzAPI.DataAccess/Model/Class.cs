using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;


[Table("Class")]

public class Class
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string Designation { get; set; }


}
