using System.Collections.Generic;

namespace MemosTask_2.Models;

public sealed class SwapiPage<T>
{
    public int Count { get; set; }
    public string? Next { get; set; }
    public string? Previous { get; set; }
    public List<T> Results { get; set; } = new List<T>();
}
