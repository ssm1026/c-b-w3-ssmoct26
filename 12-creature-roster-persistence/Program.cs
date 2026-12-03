string path = "creatures.txt";

List<Creature> creatures = new List<Creature>
{
    new Creature("Mora", "Lumen Fox", 72),
    new Creature("Kip", "Dust Eel", 18),
    new Creature("Senn", "Cloud Moth", 41)
};

File.WriteAllLines(path, creatures.Select(creature =>
    $"{creature.Name}|{creature.Species}|{creature.Energy}"));


string cinfo = File.ReadAllText(path);
Console.WriteLine(cinfo);


List<Creature> newcreatures = new List<Creature>();

string[] lines = File.ReadAllLines(path);

foreach (string line in lines)
{
    string[] parts = line.Split('|');

    Creature newcreature = new Creature(
        parts[0],
        parts[1],
        int.Parse(parts[2])
    );

    newcreatures.Add(newcreature);
}

Console.WriteLine(string.Join(Environment.NewLine, newcreatures));