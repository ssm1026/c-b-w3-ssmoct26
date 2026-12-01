public class Creature
{
    public string Name { get; set; }
    public string Species { get; set; }
    public int Energy { get; set; }
    
    public static string Savedinfo;

    public Creature(string name, string species, int energy)
    {
        Name = name;
        Species = species;
        Energy = energy;
        Savedinfo = $"string {Name}, string {Species}, string {Energy}";
    }
    // TODO: Det er valgfritt om konvertering/parsing legges her
}
