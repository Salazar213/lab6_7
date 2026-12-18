using Lab3.Heroes;
using Lab3.Storage;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Entity;

public sealed class EfHeroRepository(DbContextOptions<GameDbContext> options, HeroMapper mapper)
    : IHeroRepository
{
    private static IQueryable<HeroEntity> WithEquipment(GameDbContext db) =>
        db.Heroes.Include(h => h.Items).ThenInclude(i => i.Enchantments)
            .Include(h => h.Achievements).AsSplitQuery();

    public Hero? FindByName(string name)
    {
        using var db = new GameDbContext(options);
        using var tx = db.Database.BeginTransaction();
        var entity = WithEquipment(db).SingleOrDefault(h => h.Name == name);
        tx.Commit();
        return entity is null ? null : mapper.ToHero(entity);
    }

    public IReadOnlyList<Hero> FindAll()
    {
        using var db = new GameDbContext(options);
        using var tx = db.Database.BeginTransaction();
        var entities = WithEquipment(db).OrderBy(h => h.Id).ToList();
        tx.Commit();
        return entities.Select(mapper.ToHero).ToArray();
    }

    public void Save(Hero hero)
    {
        using var db = new GameDbContext(options);
        using var tx = db.Database.BeginTransaction();
        var entity = WithEquipment(db).SingleOrDefault(h => h.Name == hero.Name);
        if (entity is null)
        {
            entity = new HeroEntity();
            db.Heroes.Add(entity);
        }
        mapper.ToEntity(hero, entity);
        db.SaveChanges();
        tx.Commit();
    }
}