using System.ComponentModel.DataAnnotations;

namespace Todo.AuthService.Models;

public class ApplicationUser
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Role { get; set; } = string.Empty; // e.g., "Admin" or "User"

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}