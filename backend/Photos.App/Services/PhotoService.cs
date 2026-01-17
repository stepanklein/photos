using Photos.Data.Repositories;
using Photos.Data.Entities;
using Photos.Data;
using Microsoft.AspNetCore.Http;
using Photos.App.Models;
using SkiaSharp;

namespace Photos.App.Services;

public interface IPhotoService
{
    Task Upload(IFormFile photo);

    Task<List<PhotoModel>> GetAllPhotos();

    Task<BlobEntity?> GetBlob(Guid id);

    Task<bool> DeletePhoto(Guid id);

    Task<PhotoModel?> GetPhotoById(Guid id);
}


sealed class PhotoService(IPhotoRepository photoRepository, IBlobRepository blobRepository, IUnitOfWork unitOfWork)
    : IPhotoService
{
    public async Task Upload(IFormFile photo)
    {
        if (photo.Length > 2097152)
        {
            throw new Exception("Photo is way too big");

        }

        using var memoryStream = new MemoryStream();
        await photo.CopyToAsync(memoryStream);

        var type = photo.ContentType;
        var data = memoryStream.ToArray();
        var blob = new BlobEntity()
        {
            Type = type,
            Data = data
        };

        var previewData = CreatePreviewPhoto(data);
        var previewBlob = new BlobEntity()
        {
            Type = "image/jpeg",
            Data = previewData
        };

        await blobRepository.CreateBlob(blob);
        await blobRepository.CreateBlob(previewBlob);

        var photoEntity = new PhotoEntity()
        {
            DetailPhotoId = blob.Id,
            PreviewPhotoId = previewBlob.Id,
            PhotoCreated = DateTime.UtcNow
        };

        await photoRepository.CreateEntity(photoEntity);
        await unitOfWork.Commit();

    }

    public async Task<List<PhotoModel>> GetAllPhotos()
    {
        var entities = await photoRepository.GetAll();
        return entities.ToModel().ToList();
    }

    public async Task<BlobEntity?> GetBlob(Guid id)
    {
        return await blobRepository.GetById(id);
    }

    public async Task<bool> DeletePhoto(Guid id)
    {
        var entity = await photoRepository.GetById(id);
        if (entity is null)
        {
            return false;
        }

        photoRepository.DeleteEntity(entity);
        await unitOfWork.Commit();

        return true;
    }

    public async Task<PhotoModel?> GetPhotoById(Guid id)
    {
        return (await photoRepository.GetById(id))?.ToModel();
    }

    public byte[] CreatePreviewPhoto(byte[] stream)
    {
        using var skBitmap = SKBitmap.Decode(stream);


        var imageWidth = skBitmap.Info.Width;
        var imageHeight = skBitmap.Info.Height;
        var size = Math.Min(imageHeight, imageWidth);

        int xOffest = (imageWidth - size) / 2;
        int yOffest = (imageHeight - size) / 2;

        using var pixmap = new SKPixmap(skBitmap.Info, skBitmap.GetPixels());
        SkiaSharp.SKRectI rectI = new SkiaSharp.SKRectI(xOffest, yOffest, xOffest + size, yOffest + size);

        var subset = pixmap.ExtractSubset(rectI);
        using var subsetBitmap = new SKBitmap();
        subsetBitmap.InstallPixels(subset);

        var finalBitmap = subsetBitmap.Resize(new SKImageInfo(200, 200), SKSamplingOptions.Default);

        using var data = finalBitmap.Encode(SKEncodedImageFormat.Jpeg, 60);

        return data.ToArray();
    }
}
































