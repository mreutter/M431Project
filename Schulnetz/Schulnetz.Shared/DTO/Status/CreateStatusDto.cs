using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO.Status;

public class CreateStatusDto
{
    
    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }

}
