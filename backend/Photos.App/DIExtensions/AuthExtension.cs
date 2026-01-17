using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Photos.App.Config;
using Photos.App.Services;
using System.Text;

namespace Photos.App.DIExtensions;

public static class AuthExtensions
{
    public static void AddPhotosAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var config = new AuthConfig();
        configuration.GetSection("Auth").Bind(config);
        services.AddSingleton(config);
        services.AddScoped<IAuthService, AuthService>();

        services.AddAuthentication(o =>
        {
            o.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            o.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateActor = false,
                    ValidateLifetime = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config.ApiSecret)),
                    ClockSkew = TimeSpan.Zero
                };

            });
        services.AddAuthorization();
    }

}
