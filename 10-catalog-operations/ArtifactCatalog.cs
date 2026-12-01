public class ArtifactCatalog
{
    private List<Artifact> artifacts = new List<Artifact>();

    public void Add(Artifact artifact)
    {
        artifacts.Add(artifact);
    }

    public void PrintAll()
    {
        // TODO
        Console.WriteLine(artifacts.Count + " artifacts");
    }

    public Artifact FindByName(string name)
    {
        foreach (var artifact in artifacts)
        {
            if (artifact.Name == name) 
            { 
                    return artifact;
            }
        }
        return null;
    }
}
