using Dottor14FirstWeb.Models;
using System.Net.Http.Json;

namespace Dottor14FirstWeb.ConsoleApp.Proxies;

internal class FilmsProxy
{
    private readonly string url = "https://localhost:7073/api/films/";

    public async Task<IEnumerable<Film>> GetListAsync()
    {
        HttpClient client = new HttpClient();
        var films = await client.GetFromJsonAsync<IEnumerable<Film>>(url);
        if (films is null) return [];
        return films;
    }

    public async Task<Film?> GetFilmByIdAsync(int id)
    {
        var client = new HttpClient();
        return await client.GetFromJsonAsync<Film>($"{url}{id}");
    }
}
