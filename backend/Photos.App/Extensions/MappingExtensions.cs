using Photos.App.Models;
using Photos.Data.Entities;

static class MappingExtensions
{
    public static PhotoModel ToModel(this PhotoEntity entity)
    {
        return new()
        {
            Id = entity.Id,
            DetailPhotoId = entity.DetailPhotoId,
            PreviewPhotoId = entity.PreviewPhotoId,
            PhotoCreated = entity.PhotoCreated,
        };
    }

    public static IEnumerable<PhotoModel> ToModel(this IEnumerable<PhotoEntity> entity)
    {
        return entity.Select(ToModel);
    }


}
