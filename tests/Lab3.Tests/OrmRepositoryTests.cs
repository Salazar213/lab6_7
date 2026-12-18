using Lab3.Heroes;
using Lab3.Items;
using Lab6.Entity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Lab6.Tests;

public class OrmRepositoryTests
{
    [Fact]
    public void SavesHeroWithEquipment()
    {
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        var options = new DbContextOptionsBuilder<GameDbContext>().UseSqlite(connection).Options;
        using (var db = new GameDbContext(options)) db.Database.EnsureCreated();
        var catalog = DefaultCatalog.Create();
        var repository = new EfHeroRepository(options, new HeroMapper(catalog));
        var mage = HeroClass.Mage;
        var hero = new Hero.Builder().SetName("Лина").SetHeroClass(mage)
            .SetStarterKit(mage.GetStarterKit(catalog)).SetGold(17).Build();
        repository.Save(hero);
        var loaded = repository.FindByName("Лина");

        Assert.NotNull(loaded);
        Assert.Equal(17, loaded.Gold);
        Assert.Equal("apprentice-staff", loaded.Weapon.Code);
        Assert.Equal("linen-robe", loaded.Armor.Code);
        Assert.Single(repository.FindAll());
    }
}