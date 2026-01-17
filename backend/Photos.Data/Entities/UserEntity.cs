using System.ComponentModel.DataAnnotations;

namespace Photos.Data.Entities;

public sealed class UserEntity
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(250)]
    public string Username { get; set; } = default!;

    [Required]
    [MaxLength(250)]
    public string PasswordHash { get; set; } = default!;
}
