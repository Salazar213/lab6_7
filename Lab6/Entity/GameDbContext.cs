using Microsoft.EntityFrameworkCore;

namespace Lab6.Entity;

public sealed class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options)
{
    public DbSet<HeroEntity> Heroes => Set<HeroEntity>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<HeroEntity>().HasMany(h => h.Items)
            .WithOne(i => i.Hero).HasForeignKey(i => i.HeroId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<HeroEntity>().HasMany(h => h.Achievements)
            .WithOne().HasForeignKey(a => a.HeroId).OnDelete(DeleteBehavior.Cascade);
        model.Entity<HeroItemEntity>().HasMany(i => i.Enchantments)
            .WithOne().HasForeignKey(e => e.ItemId).OnDelete(DeleteBehavior.Cascade);
    }
}