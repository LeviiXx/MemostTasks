using System.Collections.Generic;

internal sealed class CrewMember
{
    public CrewMember(string name)
    {
        Name = name;
        Subordinates = new List<CrewMember>();
    }

    public string Name { get; }
    public CrewMember? Supervisor { get; private set; }
    public List<CrewMember> Subordinates { get; }

    public void AddSubordinate(CrewMember subordinate)
    {
        subordinate.Supervisor = this;
        Subordinates.Add(subordinate);
    }
}
