namespace Photos.App.Models;

public sealed class PhotoModel
{
    public Guid Id { get; set; }

    public Guid PreviewPhotoId { get; set; }

    public Guid DetailPhotoId { get; set; }

    public DateTime PhotoCreated { get; set; }
}
