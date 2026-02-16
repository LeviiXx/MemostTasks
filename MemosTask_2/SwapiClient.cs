using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using MemosTask_2.Models;

internal sealed class SwapiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private readonly Dictionary<string, SwapiPerson> _personCache;
    private readonly Dictionary<string, SwapiPlanet> _planetCache;

    public SwapiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        _personCache = new Dictionary<string, SwapiPerson>();
        _planetCache = new Dictionary<string, SwapiPlanet>();
    }

    public async Task<List<SwapiStarship>> GetAllStarshipsAsync()
    {
        List<SwapiStarship> allStarships = new List<SwapiStarship>();
        string? nextUrl = "/api/starships/";

        while (!string.IsNullOrWhiteSpace(nextUrl))
        {
            SwapiPage<SwapiStarship>? page = await GetAsync<SwapiPage<SwapiStarship>>(nextUrl);
            if (page?.Results != null)
            {
                allStarships.AddRange(page.Results);
            }

            nextUrl = page?.Next;
        }

        return allStarships;
    }

    public async Task<List<StarshipResult>> GetStarshipsWithPilotFromPlanetAsync(List<SwapiStarship> starships, string planetName)
    {
        List<StarshipResult> result = new List<StarshipResult>();

        foreach (SwapiStarship starship in starships)
        {
            if (starship.Pilots == null || starship.Pilots.Count == 0)
            {
                continue;
            }

            List<string> matchingPilots = new List<string>();

            foreach (string pilotUrl in starship.Pilots)
            {
                await AddMatchingPilotIfFromPlanetAsync(pilotUrl, planetName, matchingPilots);
            }

            if (matchingPilots.Count > 0)
            {
                result.Add(new StarshipResult(
                    name: starship.Name,
                    model: starship.Model,
                    url: starship.Url,
                    matchingPilots: matchingPilots));
            }
        }

        return result;
    }

    private async Task AddMatchingPilotIfFromPlanetAsync(string pilotUrl, string planetName, List<string> matchingPilots)
    {
        SwapiPerson? person = await GetPersonAsync(pilotUrl);
        if (person == null || string.IsNullOrWhiteSpace(person.Homeworld))
        {
            return;
        }

        SwapiPlanet? homeworld = await GetPlanetAsync(person.Homeworld);
        if (homeworld == null)
        {
            return;
        }

        if (!string.Equals(homeworld.Name, planetName, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        matchingPilots.Add(person.Name);
    }

    private async Task<SwapiPerson?> GetPersonAsync(string url)
    {
        if (_personCache.TryGetValue(url, out SwapiPerson? cachedPerson))
        {
            return cachedPerson;
        }

        SwapiPerson? person = await GetAsync<SwapiPerson>(url);
        if (person != null)
        {
            _personCache[url] = person;
        }

        return person;
    }

    private async Task<SwapiPlanet?> GetPlanetAsync(string url)
    {
        if (_planetCache.TryGetValue(url, out SwapiPlanet? cachedPlanet))
        {
            return cachedPlanet;
        }

        SwapiPlanet? planet = await GetAsync<SwapiPlanet>(url);
        if (planet != null)
        {
            _planetCache[url] = planet;
        }

        return planet;
    }

    private async Task<T?> GetAsync<T>(string url)
    {
        using HttpResponseMessage response = await _httpClient.GetAsync(url);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return default;
        }

        response.EnsureSuccessStatusCode();

        await using var contentStream = await response.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<T>(contentStream, _jsonOptions);
    }

}