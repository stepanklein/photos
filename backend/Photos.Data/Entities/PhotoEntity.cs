using System.ComponentModel.DataAnnotations;

namespace Photos.Data.Entities;

public sealed class PhotoEntity
{
    [Key]
    public Guid Id { get; set; }

    public Guid PreviewPhotoId { get; set; }

    public BlobEntity PreviewPhoto { get; set; }

    [Required]
    public Guid DetailPhotoId { get; set; }

    public BlobEntity DetailPhoto { get; set; }

    public DateTime PhotoCreated { get; set; }

    public bool Deleted { get; set; } = false;
}
