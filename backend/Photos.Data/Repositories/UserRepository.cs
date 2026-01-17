using Photos.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Photos.Data.Repositories;

public interface IUserRepository
{
    Task<UserEntity> GetByUsername(string username);
}

public sealed class UserRepository(PhotosDbContext dbContext) : IUserRepository
{

    public async Task<UserEntity> GetByUsername(string username)
    {
        return await dbContext.Users.FirstOrDefaultAsync(x => x.Username == username);
    }
}
