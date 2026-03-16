using Dottor14FirstWeb.Models;
using System.Net.Http.Json;

namespace Dottor14FirstWeb.ConsoleApp.Proxies;

internal class ActorsProxy
{
    private readonly string url = "https://localhost:7073/api/actors/";

    public async Task<IEnumerable<Actor>> GetListAsync()
    {
        HttpClient client = new HttpClient();
        var actors = await client.GetFromJsonAsync<IEnumerable<Actor>>(url);
        if (actors is null) return [];
        return actors;
    }

    public async Task<Actor?> GetActorByIdAsync(int id)
    {
        var client = new HttpClient();
        return await client.GetFromJsonAsync<Actor>($"{url}{id}");
    }
}
