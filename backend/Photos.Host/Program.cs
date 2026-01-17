using Swashbuckle.AspNetCore.Swagger;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Photos.Data;
using Photos.Data.DIExtensions;
using Photos.App.DIExtensions;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>();

    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(origins ?? [])
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddPhotoServices();

builder.Services.AddDbContext<PhotosDbContext>(
    options =>
    {
        options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.MigrationsAssembly("Photos.Data"));
    }, ServiceLifetime.Scoped);

builder.Services.AddScoped<IUnitOfWork>(x => x.GetRequiredService<PhotosDbContext>());
builder.Services.AddRepositories();

builder.Services.AddPhotosAuthentication(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

using (var scope = app.Services.CreateScope())
{

    var efContext = scope.ServiceProvider.GetRequiredService<PhotosDbContext>();
    efContext.Database.SetCommandTimeout(600);
    await efContext.Database.MigrateAsync();
}


//app.UseHttpsRedirection();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();


