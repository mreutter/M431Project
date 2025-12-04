using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class UpdateStudentDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    public int ClassId { get; set; }

    [Required]
    [MaxLength(50)]
    public string Firstname { get; set; }

    [Required]
    [MaxLength(50)]
    public string Lastname { get; set; }


}
