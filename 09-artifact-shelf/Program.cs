List<Artifact> artifacts = new List<Artifact>();

artifacts.Add(new Artifact("The Holy Grail", "Heaven", 1));
artifacts.Add(new Artifact("Golden Banana", "Kong Castle", 2));
artifacts.Add(new Artifact("MC&D Mr. Series #83", "MC&D", 999));
artifacts.Add(new Artifact("Zero-Point Energy Field Manipulator", "Black Mesa East", 3));

int count = 0;
Console.WriteLine(artifacts.Count);

foreach (Artifact artifact in artifacts)
{
    count++;
    Console.WriteLine($"{count} Name: {artifact.Name}, Origin: {artifact.Origin}, Risk: {artifact.Risk}");
}
artifacts.Add(new Artifact("Unknown Probe", "Witchspace", 4));
Console.WriteLine(artifacts.Count);

// TODO: Opprett minst fire Artifact-objekter og legg dem i listen.
// TODO: Skriv Count og alle objektene.
// TODO: Legg til ett ekstra objekt og skriv Count igjen.
