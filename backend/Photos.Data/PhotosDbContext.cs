using Microsoft.EntityFrameworkCore;
using Photos.Data.Entities;

namespace Photos.Data;

public class PhotosDbContext(DbContextOptions dbContextOptions)
    : DbContext(dbContextOptions), IUnitOfWork
{
    public DbSet<PhotoEntity> Photos { get; set; }

    public DbSet<UserEntity> Users { get; set; }

    public DbSet<BlobEntity> Blobs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserEntity>().HasData(new UserEntity() { Id = Guid.Parse("5f4c5b46-de0f-4ce3-8ae2-3cf7c9a0480a"), Username = "TestUcet", PasswordHash = "FyhxBxMHE4MRAj5QCyEqilZMSHiknhCzOVJam8xGlrE=" });
    }

    public async Task Commit()
    {
        await SaveChangesAsync();
    }
}

//dotnet ef migrations add InitialCreate --project Photo.Data --startup-project Photo.Host

