public class LabelGenerator
{
    public string CreateLabel(string rawText)
    {
        // TODO: Bruk den private helperen og returner f.eks. "LABEL: LUNAR SAMPLE"
        rawText = Normalize(rawText);
        
        return "LABEL: " + rawText;
    }

    private string Normalize(string rawText)
    {
        // TODO: Trim og gjør teksten uppercase.
        rawText = rawText.Trim().ToUpper();
        return rawText;
    }
}
