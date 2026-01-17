using Photos.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Photos.Data.Repositories;

public interface IPhotoRepository
{
    Task<PhotoEntity?> GetById(Guid id);
    Task<List<PhotoEntity>> GetAll();
    Task CreateEntity(PhotoEntity entity);
    void DeleteEntity(PhotoEntity entity);

}

public sealed class PhotoRepository(PhotosDbContext dbContext) : IPhotoRepository
{
    public async Task<PhotoEntity?> GetById(Guid id)
    {
        return await dbContext.Photos.FirstOrDefaultAsync(x => x.Id == id);
    }
    public async Task<List<PhotoEntity>> GetAll()
    {
        return await dbContext.Photos
            .Where(x => !x.Deleted)
            .ToListAsync();
    }
    public async Task CreateEntity(PhotoEntity entity)
    {
        await dbContext.AddAsync(entity);
    }
    public void DeleteEntity(PhotoEntity entity)
    {
        entity.Deleted = true;
        dbContext.Update(entity);
    }
}
