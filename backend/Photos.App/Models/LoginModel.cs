using System.ComponentModel.DataAnnotations;

namespace Photos.App.Models;

public sealed class LoginModel
{
    [MaxLength(250)]
    [Required]
    public string Username { get; set; } = default!;

    [MaxLength(250)]
    [Required]
    public string Password { get; set; } = default!;
}
