using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class SubjectDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }


}
