using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace SistemaAlmacen.MVC.Services;

public class ApiClient(HttpClient http)
{
    public async Task<List<JsonObject>> ListarAsync(string modulo)
    {
        var response = await http.GetAsync($"api/{modulo}");
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
        return await response.Content.ReadFromJsonAsync<List<JsonObject>>() ?? [];
    }
    public async Task<JsonObject?> LoginAsync(string usuario, string password)
    {
        var response = await http.PostAsJsonAsync("api/auth/login", new { usuario, password });
        if (response.StatusCode == HttpStatusCode.Unauthorized) return null;
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
        return await response.Content.ReadFromJsonAsync<JsonObject>();
    }
    public async Task GuardarAsync(string modulo, int? id, JsonObject datos)
    {
        HttpResponseMessage response = id is null
            ? await http.PostAsJsonAsync($"api/{modulo}", datos)
            : await http.PutAsJsonAsync($"api/{modulo}/{id}", datos);
        if (!response.IsSuccessStatusCode) throw new InvalidOperationException(await ErrorAsync(response));
    }
    private static async Task<string> ErrorAsync(HttpResponseMessage response) => $"La API respondió {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}";
}
