string path = "blackbox.txt";

if (!File.Exists(path))
{
    File.WriteAllText(path, "Hello World!\nHello Moon!\nHello Star!");
}
else
{
    string content = File.ReadAllText(path);
    Console.WriteLine(content);
}
// TODO: Hvis filen ikke finnes, skriv eksempeldata.
// TODO: Les så alle linjene og skriv dem ut.
