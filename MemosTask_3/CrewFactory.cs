using System;
using System.Collections.Generic;

internal static class CrewFactory
{
    public static Dictionary<string, CrewMember> CreateCrewByName()
    {
        Dictionary<string, CrewMember> members = new Dictionary<string, CrewMember>(StringComparer.OrdinalIgnoreCase)
        {
            ["Jean Luc Pickard"] = new CrewMember("Jean Luc Pickard"),
            ["William Riker"] = new CrewMember("William Riker"),
            ["Deana Troi"] = new CrewMember("Deana Troi"),
            ["Jordi La Forge"] = new CrewMember("Jordi La Forge"),
            ["Worf son of Mog"] = new CrewMember("Worf son of Mog"),
            ["Guinan"] = new CrewMember("Guinan"),
            ["Beverly Crusher"] = new CrewMember("Beverly Crusher"),
            ["Lwaxana Troi"] = new CrewMember("Lwaxana Troi"),
            ["Reginald Barkley"] = new CrewMember("Reginald Barkley"),
            ["Mr. Data"] = new CrewMember("Mr. Data"),
            ["Miles O'Brien"] = new CrewMember("Miles O'Brien"),
            ["Tasha Yar"] = new CrewMember("Tasha Yar"),
            ["K'Ehleyr"] = new CrewMember("K'Ehleyr"),
            ["Wesley Crusher"] = new CrewMember("Wesley Crusher"),
            ["Alyssa Ogawa"] = new CrewMember("Alyssa Ogawa"),
            ["Alexander Rozhenko"] = new CrewMember("Alexander Rozhenko"),
            ["Julian Bashir"] = new CrewMember("Julian Bashir")
        };

        Connect(members, "Jean Luc Pickard", "William Riker");
        Connect(members, "Jean Luc Pickard", "Deana Troi");
        Connect(members, "Jean Luc Pickard", "Jordi La Forge");

        Connect(members, "William Riker", "Worf son of Mog");
        Connect(members, "William Riker", "Guinan");
        Connect(members, "William Riker", "Beverly Crusher");

        Connect(members, "Deana Troi", "Lwaxana Troi");
        Connect(members, "Deana Troi", "Reginald Barkley");

        Connect(members, "Jordi La Forge", "Mr. Data");
        Connect(members, "Jordi La Forge", "Miles O'Brien");

        Connect(members, "Worf son of Mog", "Tasha Yar");
        Connect(members, "Worf son of Mog", "K'Ehleyr");

        Connect(members, "Beverly Crusher", "Wesley Crusher");
        Connect(members, "Beverly Crusher", "Alyssa Ogawa");

        Connect(members, "K'Ehleyr", "Alexander Rozhenko");
        Connect(members, "Alyssa Ogawa", "Julian Bashir");

        return members;
    }

    private static void Connect(Dictionary<string, CrewMember> members, string supervisorName, string subordinateName)
    {
        CrewMember supervisor = members[supervisorName];
        CrewMember subordinate = members[subordinateName];
        supervisor.AddSubordinate(subordinate);
    }
}
