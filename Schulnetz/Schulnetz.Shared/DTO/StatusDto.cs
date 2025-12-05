using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO;

public class StatusDto
{
    
    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }

}
