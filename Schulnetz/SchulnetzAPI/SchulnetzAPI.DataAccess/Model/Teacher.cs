using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;


[Table("Teacher")]

public class Teacher
{
    [Required]
    [Key]
    public int Id { get; set; }
    
    [Required]
    public int VicePrincipalId { get; set; }

    public int? SecondaryVicePrincipal { get; set; }

    [Required]
    public int SpecialisationId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Firstname { get; set; }

    [Required]
    [MaxLength(50)]
    public string Lastname { get; set; }

    [Required]
    [EmailAddress]
    [MaxLength(100)]
    public string Email { get; set; }
}
