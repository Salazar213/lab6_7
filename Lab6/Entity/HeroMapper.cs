using Lab3.Heroes;
using Lab3.Items;
using Lab3.Progress;

namespace Lab6.Entity;

public sealed class HeroMapper(ItemCatalog catalog)
{
    private static HeroItemEntity ToItemEntity(Item item, string slot)
    {
        var entity = new HeroItemEntity { ItemCode = item.Code, Slot = slot };
        foreach (var e in item.Enchantments)
            entity.Enchantments.Add(new EnchantmentEntity
            {
                EnchantmentIndex = entity.Enchantments.Count,
                Code = e.Code
            });
        return entity;
    }

    public void ToEntity(Hero hero, HeroEntity entity)
    {
        entity.Name = hero.Name;
        entity.ClassCode = hero.HeroClass.Code;
        entity.HeroLevel = hero.Level;
        entity.Experience = hero.Experience;
        entity.Gold = hero.Gold;
        entity.Items.Clear();
        entity.Items.Add(ToItemEntity(hero.Weapon, "WEAPON"));
        entity.Items.Add(ToItemEntity(hero.Armor, "ARMOR"));
        entity.Items.AddRange(hero.Inventory.Select(i => ToItemEntity(i, "BACKPACK")));

        var codes = hero.Achievements.Select(a => a.Code).ToHashSet();
        entity.Achievements.RemoveWhere(a => !codes.Contains(a.Code));
        foreach (var code in codes.Except(entity.Achievements.Select(a => a.Code)))
            entity.Achievements.Add(new AchievementEntity { Code = code });
    }

    public Hero ToHero(HeroEntity entity)
    {
        var builder = new Hero.Builder().SetName(entity.Name)
            .SetHeroClass(HeroClass.ByCode(entity.ClassCode))
            .SetLevel(entity.HeroLevel).SetExperience(entity.Experience).SetGold(entity.Gold)
            .SetAchievements(entity.Achievements.Select(a => Achievement.ByCode(a.Code)));
        var inventory = new List<Item>();
        foreach (var saved in entity.Items.OrderBy(i => i.Id))
        {
            var item = catalog.Create(saved.ItemCode);
            foreach (var e in saved.Enchantments.OrderBy(e => e.EnchantmentIndex))
                item.Enchant(Enchantment.ByCode(e.Code));
            switch (saved.Slot)
            {
                case "WEAPON" when item is Weapon weapon: builder.SetWeapon(weapon); break;
                case "ARMOR" when item is Armor armor: builder.SetArmor(armor); break;
                case "BACKPACK": inventory.Add(item); break;
                default: throw new InvalidDataException($"Предмет {saved.ItemCode} не подходит для слота {saved.Slot}");
            }
        }
        return builder.SetInventory(inventory).Build();
    }
}