internal sealed class InfectionRecord
{
    public InfectionRecord(int order, int step, string name)
    {
        Order = order;
        Step = step;
        Name = name;
    }

    public int Order { get; }
    public int Step { get; }
    public string Name { get; }
}
