using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Lab6.Entity;

[Table("heroes"), Index(nameof(Name), IsUnique = true)]
public sealed class HeroEntity
{
    public long Id { get; set; }
    public string Name { get; set; } = "";
    public string ClassCode { get; set; } = "";
    public int HeroLevel { get; set; }
    public int Experience { get; set; }
    public int Gold { get; set; }
    public List<HeroItemEntity> Items { get; } = [];
    public HashSet<AchievementEntity> Achievements { get; } = [];
}

[Table("hero_items")]
public sealed class HeroItemEntity
{
    public long Id { get; set; }
    public long HeroId { get; set; }
    public HeroEntity Hero { get; set; } = null!;
    public required string ItemCode { get; set; }
    public required string Slot { get; set; }
    public List<EnchantmentEntity> Enchantments { get; } = [];
}

[Table("hero_achievements"), PrimaryKey(nameof(HeroId), nameof(Code))]
public sealed class AchievementEntity
{
    public long HeroId { get; set; }
    public required string Code { get; set; }
}

[Table("item_enchantments"), PrimaryKey(nameof(ItemId), nameof(EnchantmentIndex))]
public sealed class EnchantmentEntity
{
    public long ItemId { get; set; }
    public int EnchantmentIndex { get; set; }
    public required string Code { get; set; }
}