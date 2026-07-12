using Microsoft.EntityFrameworkCore;
using Zyp.Domain.Entities;

namespace Zyp.Infrastructure.Data;

public class ZypDbContext : DbContext
{
    public ZypDbContext(DbContextOptions<ZypDbContext> options)
        : base(options)
    {
    }

    public DbSet<Url> Urls => Set<Url>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Url>(entity =>
        {
            entity.ToTable("Urls");
            entity.HasKey(url => url.Id);
            entity.HasIndex(url => url.ShortUrl).IsUnique();
            entity.HasIndex(url => url.LongUrl).IsUnique();
            entity.Property(url => url.ShortUrl).HasMaxLength(7).IsRequired();
            entity.Property(url => url.LongUrl).HasMaxLength(2048).IsRequired();
        });
    }
}
