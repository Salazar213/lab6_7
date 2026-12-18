using Lab3.GameServices;
using Lab3.Heroes;
using Lab3.Items;
using Lab3.World;
using Lab3.Combat;
using Lab3.Tactics;
using Lab3.Progress;
using System.Text.Json;
namespace Lab6;

public class ApiMapper(GameFacade game)
{
    public EnchantmentResponse ToEnchantment(Enchantment x)
    {
        return new EnchantmentResponse(x.Code, x.Name, x.BonusDamage, x.BonusDefense, x.BonusPrice);
    }

    public ItemResponse ToItem(Item x)
    {
        int? damage = (x as Weapon)?.Damage;
        return new ItemResponse(
            x.Code,
            x.Name,
            damage is null ? "armor" : "weapon",
            x.Description,
            x.Price,
            game.GetSellPrice(x),
            damage,
            (x as Staff)?.MinDamage ?? damage,
            (x as Staff)?.MaxDamage ?? damage,
            (x as Bow)?.CriticalChance,
            (x as Armor)?.Defense,
            x.Enchantments.Select(ToEnchantment).ToArray()
        );
    }

    public AchievementResponse ToAchievement(Achievement x)
    {
        return new AchievementResponse(x.Code, x.DisplayName, x.Description);
    }

    public HeroResponse ToHero(Hero x)
    {
        return new HeroResponse(
            x.Name,
            x.HeroClass.Code,
            x.HeroClass.DisplayName,
            x.Level,
            x.LevelDamageBonus,
            x.HeroClass.Evasion(x.Level),
            x.HeroClass.Barrier(x.Level),
            x.Health,
            x.MaxHealth,
            x.Experience,
            x.ExperienceToNextLevel,
            x.Gold,
            ToItem(x.Weapon),
            ToItem(x.Armor),
            x.Inventory.Select((value, index) => new InventoryEntryResponse(index, ToItem(value))).ToArray(),
            x.Achievements.Select(ToAchievement).ToArray()
        );
    }

    public HeroClassResponse ToHeroClass(HeroClass x)
    {
        return new HeroClassResponse(
            x.Code,
            x.DisplayName,
            x.BaseHealth,
            x.Evasion(),
            x.Barrier(),
            game.GetStarterKit(x.Code).Select(ToItem).ToArray()
        );
    }

    public LocationResponse ToLocation(Location x)
    {
        return new LocationResponse(x.Code, x.DisplayName, x.RecommendedLevel);
    }

    public TacticResponse ToTactic(ITactic x)
    {
        return new TacticResponse(x.Code, x.DisplayName, x.Description);
    }

    public ParticipantResponse ToParticipant(Participant x)
    {
        return new ParticipantResponse(x.Code, x.Name, x.MaxHealth);
    }

    public BattleEventResponse ToEvent(BattleEvent x)
    {
        return new BattleEventResponse(x.Round,
                    JsonNamingPolicy.SnakeCaseLower.ConvertName(x.Type.ToString()),
                    JsonNamingPolicy.SnakeCaseLower.ConvertName(x.Source.ToString()),
                    JsonNamingPolicy.SnakeCaseLower.ConvertName(x.Target.ToString()),
                    x.Amount,
                    x.TargetHealthAfter);
    }

    public BattleResponse ToBattle(BattleReport x)
    {
        return new BattleResponse(
            ToParticipant(x.Hero),
            ToParticipant(x.Enemy),
            x.Outcome.ToString().ToLowerInvariant(),
            x.Events.Select(ToEvent).ToArray()
        );
    }

    public RewardsResponse ToRewards(Rewards x)
    {
        return new RewardsResponse(x.Experience, x.Gold, x.Loot is null ? [] : [ToItem(x.Loot)], x.LevelsGained);
    }

    public TradeResponse ToTradeResponse(Item item, int goldChange, HeroResponse hero) =>
        new(ToItem(item), goldChange, hero);

    public EquipmentChangeResponse ToEquipmentChangeResponse(Item item, HeroResponse hero) =>
        new(ToItem(item), hero);

    public ExpeditionResultResponse ToExpeditionResultResponse(ExpeditionReport report, HeroResponse hero) =>
        new(ToExpedition(report), hero);

    public ExpeditionResponse ToExpedition(ExpeditionReport x)
    {
        return new ExpeditionResponse(
            x.Seed.ToString(System.Globalization.CultureInfo.InvariantCulture),
            x.LocationCode,
            x.TacticCode,
            ToBattle(x.Battle),
            ToRewards(x.Rewards)
        );
    }
}