using System.Collections.Generic;

internal static class CrewService
{
    public static List<CrewMember> GetAllSubordinates(CrewMember manager)
    {
        List<CrewMember> result = new List<CrewMember>();
        Stack<CrewMember> stack = new Stack<CrewMember>();

        for (int i = manager.Subordinates.Count - 1; i >= 0; i--)
        {
            stack.Push(manager.Subordinates[i]);
        }

        while (stack.Count > 0)
        {
            CrewMember current = stack.Pop();
            result.Add(current);

            for (int i = current.Subordinates.Count - 1; i >= 0; i--)
            {
                stack.Push(current.Subordinates[i]);
            }
        }

        return result;
    }

    public static List<InfectionRecord> GetPossibleInfectedBeforeCaptain(
        CrewMember source,
        CrewMember captain)
    {
        Queue<(CrewMember Member, int Step)> queue = new Queue<(CrewMember Member, int Step)>();
        HashSet<CrewMember> visited = new HashSet<CrewMember>();
        List<InfectionRecord> discoveredOrder = new List<InfectionRecord>();

        queue.Enqueue((source, 0));
        visited.Add(source);

        int captainStep = -1;

        while (queue.Count > 0)
        {
            (CrewMember member, int step) = queue.Dequeue();

            if (member == captain)
            {
                captainStep = step;
                break;
            }

            foreach (CrewMember neighbor in GetNeighbours(member))
            {
                if (visited.Contains(neighbor))
                {
                    continue;
                }

                visited.Add(neighbor);
                int nextStep = step + 1;
                queue.Enqueue((neighbor, nextStep));
                discoveredOrder.Add(new InfectionRecord(discoveredOrder.Count + 1, nextStep, neighbor.Name));
            }
        }

        if (captainStep < 0)
        {
            return discoveredOrder;
        }

        List<InfectionRecord> filtered = new List<InfectionRecord>();
        foreach (InfectionRecord item in discoveredOrder)
        {
            if (item.Step < captainStep)
            {
                filtered.Add(item);
            }
        }

        filtered.Add(new InfectionRecord(filtered.Count + 1, captainStep, captain.Name));

        return filtered;
    }

    private static IEnumerable<CrewMember> GetNeighbours(CrewMember member)
    {
        if (member.Supervisor != null)
        {
            yield return member.Supervisor;
        }

        foreach (CrewMember subordinate in member.Subordinates)
        {
            yield return subordinate;
        }
    }
}
