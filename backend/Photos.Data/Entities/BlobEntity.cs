using System.ComponentModel.DataAnnotations;

namespace Photos.Data.Entities;

public sealed class BlobEntity
{
    [Key]
    public Guid Id { get; set; }

    [MaxLength(30)]
    [Required]
    public string Type { get; set; } = default!;

    [Required]
    public byte[] Data { get; set; } = default!;

}
