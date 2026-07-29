using Evintify.Enums;
using System.ComponentModel.DataAnnotations;

namespace Evintify.DTOs;

public class RegisterDto
{
    [Required]
    public string? Name { get; set; }
    [Required]
    public string? Email { get; set; }
    [Required]
    public string? Password { get; set; }
    [Required]
    public Role Role { get; set; }
}
