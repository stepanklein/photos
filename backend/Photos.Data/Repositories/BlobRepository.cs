using Photos.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Photos.Data.Repositories;

public interface IBlobRepository
{
    Task<BlobEntity?> GetById(Guid id);

    Task CreateBlob(BlobEntity blobEntity);
}

public sealed class BlobRepository(PhotosDbContext dbContext) : IBlobRepository
{

    public async Task<BlobEntity?> GetById(Guid id)
    {
        return await dbContext.Blobs.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task CreateBlob(BlobEntity blobEntity)
    {
        await dbContext.AddAsync(blobEntity);
    }
}
