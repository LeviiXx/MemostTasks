using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using MemosTask_2.Helpers;
using MemosTask_2.Models;

internal static class Program
{
    private const string TargetPlanet = "Kashyyyk";

    private static async Task Main()
    {
        using HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://swapi.dev")
        };
        httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("MemosTask2Console/1.0");

        try
        {
            SwapiClient swapiClient = new SwapiClient(httpClient);

            List<SwapiStarship> starships = await swapiClient.GetAllStarshipsAsync();
            List<StarshipResult> matchingStarships = await swapiClient.GetStarshipsWithPilotFromPlanetAsync(starships, TargetPlanet);

            SearchResult result = new SearchResult(
                planet: TargetPlanet,
                count: matchingStarships.Count,
                results: matchingStarships);

            JsonSerializerOptions jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            Console.WriteLine(JsonSerializer.Serialize(result, jsonOptions));
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine("Request to SWAPI failed: " + ex.Message);
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("Request timed out while calling SWAPI.");
        }
    }
}

