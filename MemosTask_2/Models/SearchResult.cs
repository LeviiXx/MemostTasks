using System.Collections.Generic;

namespace MemosTask_2.Models;

public sealed class SearchResult
{
    public SearchResult(string planet, int count, List<StarshipResult> results)
    {
        Planet = planet;
        Count = count;
        Results = results;
    }

    public string Planet { get; }
    public int Count { get; }
    public List<StarshipResult> Results { get; }
}
