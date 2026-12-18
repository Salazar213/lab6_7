using System.Text.RegularExpressions;
using Lab3.Core;

namespace Lab6;

public sealed class InvalidField(string key) : Exception("Проверьте значение поля " + key)
{
    public string Field => key;
}

public static class RequestFields
{
    private static readonly Regex HeroName = new(@"\A[\p{L}\p{N} _-]{1,20}\z", RegexOptions.CultureInvariant);

    public static string Text(string? value, string key, bool heroName = false)
    {
        if (string.IsNullOrWhiteSpace(value) || (heroName && !HeroName.IsMatch(value))) throw new InvalidField(key);
        return value;
    }

    public static int Index(int? value)
    {
        if (value is null or < 0) throw new InvalidField("inventoryIndex");
        return value.Value;
    }

    public static void Check(CreateHeroRequest body)
    {
        Text(body.Name, "name", heroName: true);
        Text(body.HeroClassCode, "heroClassCode");
    }

    public static void Check(PurchaseRequest body) => Text(body.ItemCode, "itemCode");

    public static void Check(InventoryRequest body)
    {
        Index(body.InventoryIndex);
    }

    public static void Check(ExpeditionRequest body)
    {
        Text(body.LocationCode, "locationCode");
        Text(body.TacticCode, "tacticCode");
    }
}

public static class ApiErrors
{
    public static async Task Handle(HttpContext context, Func<Task> next)
    {
        try { await next(); }
        catch (Exception e)
        {
            var (status, code) = e switch
            {
                InvalidField => (400, "VALIDATION_ERROR"),
                UnknownCodeException => (400, "UNKNOWN_CODE"),
                InventoryIndex => (400, "INVALID_INVENTORY_INDEX"),
                HeroNotFoundException => (404, "HERO_NOT_FOUND"),
                HeroNameTakenException => (409, "HERO_NAME_TAKEN"),
                InsufficientGoldException => (409, "INSUFFICIENT_GOLD"),
                _ => (500, "INTERNAL_ERROR")
            };
            if (status == 500) Console.Error.WriteLine(e);
            var message = status == 500 ? "Не удалось выполнить запрос"
                : e.Message;
            FieldError[] fields = e is InvalidField invalid ? [new(invalid.Field, message)] : [];
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new ApiError(code, message, fields));
        }
    }
}