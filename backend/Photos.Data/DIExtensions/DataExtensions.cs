using Microsoft.Extensions.DependencyInjection;
using Photos.Data.Repositories;

namespace Photos.Data.DIExtensions;

public static class DataExtensions
{
    public static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IPhotoRepository, PhotoRepository>();
        services.AddScoped<IBlobRepository, BlobRepository>();
    }
}
