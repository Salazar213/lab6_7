namespace Lab6;

public static class Controllers
{
    public static void Register(WebApplication app)
    {
        Catalog(app);
        Heroes(app);
        Gameplay(app);
    }

    private static void Catalog(WebApplication app)
    {
        const string tag = "Игровой каталог";
        app.MapGet("/api/v1/hero-classes", (GameApiService game) => {
            return game.Classes();
        }).Described(tag, "Классы героев и стартовое снаряжение").Produces<HeroClassResponse[]>();
        app.MapGet("/api/v1/locations", (GameApiService game) => {
            return game.Locations();
        }).Described(tag, "Локации и рекомендуемые уровни").Produces<LocationResponse[]>();
        app.MapGet("/api/v1/tactics", (GameApiService game) => {
            return game.Tactics();
        }).Described(tag, "Тактики боя").Produces<TacticResponse[]>();
        app.MapGet("/api/v1/shop/items", (GameApiService game) => {
            return game.Shop();
        }).Described(tag, "Ассортимент магазина").Produces<ItemResponse[]>();
    }
    private static void Heroes(WebApplication app)
    {
        const string tag = "Герои";
        app.MapGet("/api/v1/heroes", (GameApiService game) => {
            return game.Heroes();
        }).Described(tag, "Список героев").Produces<HeroResponse[]>();
        app.MapPost("/api/v1/heroes", (GameApiService game, CreateHeroRequest body) => {
            RequestFields.Check(body);
            var hero = game.Create(body);
            return Results.Created("/api/v1/heroes/" + Uri.EscapeDataString(hero.Name), hero);
        }).Described(tag, "Создать героя")
            .Produces<HeroResponse>(StatusCodes.Status201Created)
            .Produces<ApiError>(StatusCodes.Status400BadRequest)
            .Produces<ApiError>(StatusCodes.Status409Conflict);
        app.MapGet("/api/v1/heroes/{heroName}", (GameApiService game, string heroName) => {
            return game.Hero(heroName);
        }).Described(tag, "Герой, инвентарь, экипировка и достижения")
            .Produces<HeroResponse>()
            .Produces<ApiError>(StatusCodes.Status404NotFound);
    }
    private static void Gameplay(WebApplication app)
    {
        const string tag = "Игра";
        app.MapPost("/api/v1/heroes/{heroName}/purchases", (GameApiService game, string heroName, PurchaseRequest body) => {
            RequestFields.Check(body);
            return game.Buy(heroName, body);
        }).Played(tag, "Купить предмет").Produces<TradeResponse>()
            .Produces<ApiError>(StatusCodes.Status409Conflict);
        app.MapPost("/api/v1/heroes/{heroName}/sales", (GameApiService game, string heroName, InventoryRequest body) => {
            RequestFields.Check(body);
            return game.Sell(heroName, body);
        }).Played(tag, "Продать предмет из инвентаря").Produces<TradeResponse>()
            .Produces<ApiError>(StatusCodes.Status400BadRequest);
        app.MapPost("/api/v1/heroes/{heroName}/equipment-changes", (GameApiService game, string heroName, InventoryRequest body) => {
            RequestFields.Check(body);
            return game.Equip(heroName, body);
        }).Played(tag, "Экипировать предмет").Produces<EquipmentChangeResponse>()
            .Produces<ApiError>(StatusCodes.Status400BadRequest);
        app.MapPost("/api/v1/heroes/{heroName}/expeditions", (GameApiService game, string heroName, ExpeditionRequest body) => {
            RequestFields.Check(body);
            return game.Explore(heroName, body);
        }).Played(tag, "Провести экспедицию").Produces<ExpeditionResultResponse>();
        app.MapGet("/api/v1/heroes/{heroName}/expeditions", (GameApiService game, string heroName) => {
            return game.Journal(heroName);
        }).Played(tag, "Журнал экспедиций").Produces<ExpeditionResponse[]>();
    }

    private static RouteHandlerBuilder Described(this RouteHandlerBuilder route, string tag, string summary) =>
        route.WithTags(tag).WithSummary(summary).Produces<ApiError>(StatusCodes.Status500InternalServerError);

    private static RouteHandlerBuilder Played(this RouteHandlerBuilder route, string tag, string summary) =>
        route.Described(tag, summary).Produces<ApiError>(StatusCodes.Status404NotFound);
}