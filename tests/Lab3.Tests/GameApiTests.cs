using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.Extensions.DependencyInjection;

namespace Lab6.Tests;

public class GameApiTests
{
    private static async Task WithClient(Func<HttpClient, Task> test)
    {
        var directory = Directory.CreateTempSubdirectory();
        try
        {
            await using var app = GameApplication.Build(Path.Combine(directory.FullName, "heroes.json"), "http://127.0.0.1:0");
            await app.StartAsync();
            var addresses = app.Services.GetRequiredService<IServer>().Features.Get<IServerAddressesFeature>()!;
            using var client = new HttpClient { BaseAddress = new Uri(addresses.Addresses.Single()) };
            await test(client);
        }
        finally { directory.Delete(true); }
    }
    [Fact]
    public Task ReadCreatedHero() => WithClient(async client => {
        // Arrange
        var request = new { name = "Маг Артур", heroClassCode = "mage" };
        // Act
        var created = await client.PostAsJsonAsync("/api/v1/heroes", request);
        var location = created.Headers.Location!;
        var loaded = await client.GetAsync(location);
        // Assert
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Contains("%20", location.OriginalString);
        Assert.Equal(HttpStatusCode.OK, loaded.StatusCode);
        Assert.Equal("Маг Артур", (string?)(await loaded.Content.ReadFromJsonAsync<JsonObject>())!["name"]);
    });
    [Fact]
    public Task RejectBlankName() => WithClient(async client => {
        // Arrange
        var request = new { name = " ", heroClassCode = "mage" };
        // Act
        var response = await client.PostAsJsonAsync("/api/v1/heroes", request);
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("VALIDATION_ERROR", (string?)(await response.Content.ReadFromJsonAsync<JsonObject>())!["code"]);
    });
    [Fact]
    public Task InvalidIndexKeepsItem() => WithClient(async client => {
        // Arrange
        var created = await client.PostAsJsonAsync("/api/v1/heroes", new { name = "Merlin", heroClassCode = "mage" });
        var path = created.Headers.Location!.OriginalString;
        var bought = await client.PostAsJsonAsync(path + "/purchases", new { itemCode = "chainmail" });
        // Act
        var sale = await client.PostAsJsonAsync(path + "/sales", new { inventoryIndex = 1 });
        var hero = await client.GetFromJsonAsync<JsonObject>(path);
        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, sale.StatusCode);
        Assert.Equal("INVALID_INVENTORY_INDEX", (string?)(await sale.Content.ReadFromJsonAsync<JsonObject>())!["code"]);
        Assert.True(JsonNode.DeepEquals((await bought.Content.ReadFromJsonAsync<JsonObject>())!["hero"], hero));
    });
}