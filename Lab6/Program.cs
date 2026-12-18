var file = Environment.GetEnvironmentVariable("GAME_SAVE_FILE") ?? "saves/api-heroes.json";
var port = Environment.GetEnvironmentVariable("PORT") ?? "9090";
var storage = Environment.GetEnvironmentVariable("GAME_STORAGE") ?? "orm";
GameApplication.Build(file, "http://127.0.0.1:" + port, storage).Run();