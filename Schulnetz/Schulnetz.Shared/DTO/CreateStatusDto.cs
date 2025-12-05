using System.ComponentModel.DataAnnotations;

namespace Schulnetz.Shared.DTO;

public class CreateStatusDto
{
    
    [Required]
    [MaxLength(20)]
    public string Designation { get; set; }

}
