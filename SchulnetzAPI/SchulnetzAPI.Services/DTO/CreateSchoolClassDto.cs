using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class CreateSchoolClassDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string Designation { get; set; }


}
