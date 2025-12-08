using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.VicePrincipal;

public class UpdateVicePrincipalDto
{
    
    [Required]
    public int DepartmentId { get; set; }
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
