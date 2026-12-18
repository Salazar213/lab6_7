using Lab3.GameServices;
namespace Lab6;

public sealed class InventoryIndex() : Exception("Нет предмета с таким индексом");
public class GameApiService(GameFacade game)
{
    private readonly ApiMapper mapper = new(game);
    private readonly object gate = new();

    public HeroClassResponse[] Classes()
    {
        lock (gate)
        {
            return game.HeroClasses.Select(mapper.ToHeroClass).ToArray();
        }
    }

    public LocationResponse[] Locations()
    {
        lock (gate)
        {
            return game.Locations.Select(mapper.ToLocation).ToArray();
        }
    }

    public TacticResponse[] Tactics()
    {
        lock (gate)
        {
            return game.Tactics.Select(mapper.ToTactic).ToArray();
        }
    }

    public ItemResponse[] Shop()
    {
        lock (gate)
        {
            return game.Showcase.Select(mapper.ToItem).ToArray();
        }
    }

    public HeroResponse[] Heroes()
    {
        lock (gate)
        {
            return game.Heroes.Select(mapper.ToHero).ToArray();
        }
    }

    public HeroResponse Create(CreateHeroRequest q)
    {
        lock (gate)
        {
            var created = game.CreateHero(q.Name!, q.HeroClassCode!);
            return mapper.ToHero(created);
        }
    }

    public HeroResponse Hero(string name)
    {
        lock (gate)
        {
            return mapper.ToHero(game.GetHero(name));
        }
    }

    public TradeResponse Buy(string name, PurchaseRequest q)
    {
        lock (gate)
        {
            var item = game.Buy(name, q.ItemCode!);
            return mapper.ToTradeResponse(item, -item.Price, Hero(name));
        }
    }

    private Lab3.Items.Item CheckInventory(string name, InventoryRequest q)
    {
        var h = game.GetHero(name);
        var index = q.InventoryIndex!.Value;
        if (index < 0 || index >= h.Inventory.Count) throw new InventoryIndex();
        return h.Inventory[index];
    }

    public TradeResponse Sell(string name, InventoryRequest q)
    {
        lock (gate)
        {
            var item = CheckInventory(name, q);
            var price = game.Sell(name, q.InventoryIndex!.Value);
            return mapper.ToTradeResponse(item, price, Hero(name));
        }
    }

    public EquipmentChangeResponse Equip(string name, InventoryRequest q)
    {
        lock (gate)
        {
            CheckInventory(name, q);
            var item = game.Equip(name, q.InventoryIndex!.Value);
            return mapper.ToEquipmentChangeResponse(item, Hero(name));
        }
    }

    public ExpeditionResultResponse Explore(string name, ExpeditionRequest q)
    {
        lock (gate)
        {
            var report = game.Explore(name, q.LocationCode!, q.TacticCode!);
            return mapper.ToExpeditionResultResponse(report, Hero(name));
        }
    }

    public ExpeditionResponse[] Journal(string name)
    {
        lock (gate)
        {
            game.GetHero(name);
            return game.GetJournal(name).Select(mapper.ToExpedition).ToArray();
        }
    }
}