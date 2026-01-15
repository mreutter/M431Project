using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchulnetzAPI.DataAccess.Model;

[Table("useraccount")]
public class UserAccount
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Role { get; set; } = "Teacher";

    public int? TeacherId { get; set; }
    public int? VicePrincipalId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    
}
