using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class CreateSubjectDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }


}
