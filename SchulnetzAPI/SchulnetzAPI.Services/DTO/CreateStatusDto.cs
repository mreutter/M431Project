using System.ComponentModel.DataAnnotations;

namespace SchulnetzAPI.Services.DTO;

public class CreateStatusDto
{
    [Required]
    [Key]
    public int Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }


}
