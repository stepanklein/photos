using Photos.App.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Photos.App.DIExtensions;

public static class PhotoServiceExtensions
{
    public static void AddPhotoServices(this IServiceCollection services)
    {
        services.AddScoped<IPhotoService, PhotoService>();
    }
}
