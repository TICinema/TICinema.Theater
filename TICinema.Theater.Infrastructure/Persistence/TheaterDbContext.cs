using Microsoft.EntityFrameworkCore;
using TICinema.Theater.Domain.Entities;

namespace TICinema.Theater.Infrastructure.Persistence;

public class TheaterDbContext(DbContextOptions<TheaterDbContext> options) : DbContext(options)
{
    public DbSet<TheaterEntity> Theaters => Set<TheaterEntity>();
    public DbSet<SeatEntity> Seats => Set<SeatEntity>();
    public DbSet<HallEntity> Halls => Set<HallEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TheaterEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            
            // Как и в видео: Slug должен быть уникальным
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(255);

            entity.Property(e => e.Address).IsRequired();
            entity.Property(e => e.Location).IsRequired();
            
            entity.HasMany(e => e.HallEntities)
                .WithOne(e => e.Theater)
                .HasForeignKey(e => e.TheaterId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<HallEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            
            entity.HasMany(e => e.Seats)
                .WithOne(e => e.Hall)
                .HasForeignKey(e => e.HallId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        modelBuilder.Entity<SeatEntity>(entity =>
        {
            entity.HasKey(e => e.Id);
        
            // Важно для денег: указываем точность (18 знаков всего, 2 после запятой)
            entity.Property(e => e.Price).HasPrecision(18, 2);

            entity.Property(e => e.Type).IsRequired();
        
            // Можно добавить составной индекс, чтобы нельзя было создать 
            // два места с одинаковым номером и рядом в одном зале
            entity.HasIndex(e => new { e.HallId, e.Row, e.Number }).IsUnique();
        });
    }
}