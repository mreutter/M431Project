using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Status;

public class StatusDto
{
    
    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }

}
