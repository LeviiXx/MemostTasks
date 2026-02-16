using System;
using System.Collections.Generic;
using System.Linq;

internal static class Program
{
    private const string CaptainName = "Jean Luc Pickard";

    private static void Main()
    {
        Dictionary<string, CrewMember> crewByName = CrewFactory.CreateCrewByName();
        CrewMember captain = crewByName[CaptainName];

        Console.WriteLine();
        Console.WriteLine(" - Posádka ENTERPRISE - ");
        Console.WriteLine();
        Console.WriteLine("Kapitán: " + CaptainName);
        Console.WriteLine();

        while (true)
        {
            PrintMenu();
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    PrintCrewNames(crewByName);
                    break;
                case "2":
                    RunSubordinateLookup(crewByName);
                    break;
                case "3":
                    RunInfectionSimulation(crewByName, captain);
                    break;
                case "0":
                    Console.WriteLine("Ukončování...");
                    return;
                default:
                    Console.WriteLine("Neplatná volba. Použijte 0, 1, 2 nebo 3");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        Console.WriteLine("Vyberte možnost:");
        Console.WriteLine("1 - Zobrazit celou posádku");
        Console.WriteLine("2 - Vyhledat podřízené podle jména");
        Console.WriteLine("3 - Simulace infekce");
        Console.WriteLine("0 - Ukončit");
        System.Console.WriteLine();
        Console.Write("Vaše volba: ");
    }

    private static void RunSubordinateLookup(Dictionary<string, CrewMember> crewByName)
    {
        Console.WriteLine();
        Console.WriteLine("Vyhledávání podřízeného podle jména");
        Console.WriteLine();
        PrintCrewNames(crewByName);
        Console.WriteLine();

        CrewMember? manager = GetMember(crewByName, "Zadejte jméno osoby (nebo stiksněte 0 pro krok zpět): ");
        if (manager == null)
        {
            return;
        }

        List<CrewMember> subordinates = CrewService.GetAllSubordinates(manager);
        Console.WriteLine();
        Console.WriteLine("Všichní podřízení od " + manager.Name + " :");

        if (subordinates.Count == 0)
        {
            Console.WriteLine("Osoba nemá žádné podřízené");
            return;
        }

        for (int i = 0; i < subordinates.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + subordinates[i].Name);
        }
    }

    private static void RunInfectionSimulation(Dictionary<string, CrewMember> crewByName, CrewMember captain)
    {
        Console.WriteLine();
        Console.WriteLine("Simulace infekce");
        CrewMember? source = GetMember(crewByName, "Zadejte jméno prvního nakaženého člena (nebo stiksněte 0 pro krok zpět): ");
        if (source == null)
        {
            return;
        }

        List<InfectionRecord> untilCaptain = CrewService.GetPossibleInfectedBeforeCaptain(source, captain);

        Console.WriteLine();
        Console.WriteLine("Nakažení členové posádky před tím než se nakazil kapitán:");

        if (source == captain)
        {
            Console.WriteLine("Kapitán je první nakažený.");
            return;
        }

        if (untilCaptain.Count == 0)
        {
            Console.WriteLine("Nikdo nemohl být nakažen před kapitánem.");
            return;
        }

        foreach (InfectionRecord record in untilCaptain)
        {
            Console.WriteLine(record.Order + ". " + record.Name + " (Krok " + record.Step + ")");
        }
    }

    private static CrewMember? GetMember(Dictionary<string, CrewMember> crewByName, string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (input != null && input.Trim() == "0")
            {
                return null;
            }

            if (TryGetMember(crewByName, input, out CrewMember? member))
            {
                return member;
            }

            Console.WriteLine("Člen nenalezen. zkuste to znovu (nebo stiksněte 0 pro krok zpět)");
        }
    }

    private static bool TryGetMember(Dictionary<string, CrewMember> crewByName, string? input, out CrewMember? member)
    {
        member = null;
        if (string.IsNullOrWhiteSpace(input))
        {
            return false;
        }

        string normalizedInput = input.Trim();

        if (crewByName.TryGetValue(normalizedInput, out member))
        {
            return true;
        }

        List<CrewMember> partialMatches = crewByName.Values
            .Where(m => m.Name.Contains(normalizedInput, StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (partialMatches.Count == 1)
        {
            member = partialMatches[0];
            return true;
        }

        if (partialMatches.Count > 1)
        {
            Console.WriteLine("Více než jeden člen se podobá tvému hledanému členovi: ");
            foreach (CrewMember match in partialMatches)
            {
                Console.WriteLine("- " + match.Name);
            }
        }

        return false;
    }

    private static void PrintCrewNames(Dictionary<string, CrewMember> crewByName)
    {
        Console.WriteLine();
        Console.WriteLine("Jména posádky:");
        foreach (string name in crewByName.Keys)
        {
            Console.WriteLine("- " + name);
        }
    }
}
