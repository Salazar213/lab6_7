using Lab3.GameServices;
using Lab6;
using Lab6.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.Swagger;
using Swashbuckle.AspNetCore.SwaggerGen;

public static class GameApplication
{
    public static WebApplication Build(string file, string url, string storage = "file")
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseUrls(url);
        GameFacade game;
        if (storage == "orm")
        {
            // Для PostgreSQL подключите провайдер Npgsql и замените UseSqlite на UseNpgsql.
            var options = new DbContextOptionsBuilder<GameDbContext>()
                .UseSqlite(builder.Configuration.GetConnectionString("Game") ?? "Data Source=heroes.sqlite")
                .LogTo(Console.WriteLine, [DbLoggerCategory.Database.Command.Name], LogLevel.Information)
                .Options;
            using var db = new GameDbContext(options);
            db.Database.EnsureCreated();
            game = new GameFacade(catalog => new EfHeroRepository(options, new HeroMapper(catalog)));
        }
        else if (storage == "file")
        {
            game = new GameFacade(file);
        }
        else
        {
            throw new ArgumentException(storage);
        }
        builder.Services.AddSingleton(new GameApiService(game));
        builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(options => {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "API нашей замечательной игры",
                Version = "1.0.0"
            });
            options.AddServer(new OpenApiServer { Url = "/" });
            options.SupportNonNullableReferenceTypes();
        });
        var app = builder.Build();
        app.Use(ApiErrors.Handle);
        app.UseSwaggerUI(options => {
            options.RoutePrefix = "docs";
            options.SwaggerEndpoint("/openapi", "API нашей замечательной игры");
            options.EnableTryItOutByDefault();
        });
        app.MapGet("/openapi", async (ISwaggerProvider swagger) => {
            var json = await swagger.GetSwagger("v1").SerializeAsJsonAsync(OpenApiSpecVersion.OpenApi3_1);
            return Results.Content(json, "application/json");
        }).ExcludeFromDescription();
        Controllers.Register(app);
        return app;
    }
}