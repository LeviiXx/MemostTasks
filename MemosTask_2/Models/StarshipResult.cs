using System.Collections.Generic;

namespace MemosTask_2.Models;

public sealed class StarshipResult
{
    public StarshipResult(string name, string model, string url, List<string> matchingPilots)
    {
        Name = name;
        Model = model;
        Url = url;
        MatchingPilots = matchingPilots;
    }

    public string Name { get; }
    public string Model { get; }
    public string Url { get; }
    public List<string> MatchingPilots { get; }
}
