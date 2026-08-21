using System.Text.Json.Nodes;

namespace SistemaAlmacen.MVC.Models;
public class ModulePageViewModel
{
    public required ModuleDefinition Module { get; init; }
    public List<JsonObject> Items { get; init; } = [];
    public JsonObject? Item { get; init; }
    public string? Error { get; init; }
}
