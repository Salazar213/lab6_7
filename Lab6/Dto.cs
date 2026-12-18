using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Lab6;

public record CreateHeroRequest(
    [property: Required]
    [property: MaxLength(20)]
    [property: RegularExpression(@"[\p{L}\p{N} _-]+")]
    [property: Description("Уникальное имя героя")]
    string? Name,
    [property: Required]
    [property: Description("Код класса")]
    string? HeroClassCode
);

public record PurchaseRequest(
    [property: Required]
    [property: Description("Код предмета")]
    string? ItemCode
);

public record InventoryRequest(
    [property: Required]
    [property: Range(0, int.MaxValue)]
    [property: Description("Индекс предмета в полученном инвентаре, начиная с нуля")]
    int? InventoryIndex
);

public record ExpeditionRequest(
    [property: Required]
    [property: Description("Код локации")]
    string? LocationCode,
    [property: Required]
    [property: Description("Код тактики")]
    string? TacticCode
);

public record EnchantmentResponse(
    string Code,
    string Name,
    int BonusDamage,
    double BonusDefense,
    int BonusPrice
);

public record ItemResponse(
    string Code,
    string Name,
    [property: Description("weapon или armor")]
    string Type,
    string Description,
    int Price,
    int SellPrice,
    int? Damage,
    int? MinDamage,
    int? MaxDamage,
    double? CriticalChance,
    double? Defense,
    EnchantmentResponse[] Enchantments
);

public record InventoryEntryResponse(
    int InventoryIndex,
    ItemResponse Item
);

public record AchievementResponse(
    string Code,
    string Name,
    string Description
);

public record HeroResponse(
    string Name,
    string HeroClassCode,
    string HeroClassName,
    int Level,
    int LevelDamageBonus,
    double Evasion,
    int Barrier,
    int Health,
    int MaxHealth,
    int Experience,
    int ExperienceToNextLevel,
    int Gold,
    ItemResponse Weapon,
    ItemResponse Armor,
    InventoryEntryResponse[] Inventory,
    AchievementResponse[] Achievements
);

public record HeroClassResponse(
    string Code,
    string Name,
    int BaseHealth,
    double Evasion,
    int Barrier,
    ItemResponse[] StarterKit
);

public record LocationResponse(
    string Code,
    string Name,
    int RecommendedLevel
);

public record TacticResponse(
    string Code,
    string Name,
    string Description
);

public record TradeResponse(
    ItemResponse Item,
    int GoldChange,
    HeroResponse Hero
);

public record EquipmentChangeResponse(
    ItemResponse Item,
    HeroResponse Hero
);

public record ParticipantResponse(
    string Code,
    string Name,
    int MaxHealth
);

public record BattleEventResponse(
    int Round,
    string Type,
    string Source,
    string Target,
    int Amount,
    int TargetHealthAfter
);

public record BattleResponse(
    ParticipantResponse Hero,
    ParticipantResponse Enemy,
    string Outcome,
    BattleEventResponse[] Events
);

public record RewardsResponse(
    int Experience,
    int Gold,
    ItemResponse[] Loot,
    int LevelsGained
);

public record ExpeditionResponse(
    string Seed,
    string LocationCode,
    string TacticCode,
    BattleResponse Battle,
    RewardsResponse Rewards
);

public record ExpeditionResultResponse(
    ExpeditionResponse Expedition,
    HeroResponse Hero
);

public record FieldError(
    string Field,
    string Message
);

public record ApiError(
    string Code,
    string Message,
    FieldError[] Fields
);