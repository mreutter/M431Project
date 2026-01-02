using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Teacher;

public class TeacherDto
{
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
