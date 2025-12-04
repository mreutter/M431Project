using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class CreateSpecialisationDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Designation { get; set; }


}
