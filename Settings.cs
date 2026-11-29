namespace HelloWorld;

public class Settings
{
    public const string FileName = "Settings.json";

    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    // Add your mod settings here
    // They will be automatically loaded/saved to Settings.json

    public static Settings Load(string path)
    {
        return JsonSerializer.Deserialize<Settings>(File.ReadAllText(path), Options)
            ?? throw new InvalidDataException($"{FileName} is empty.");
    }

    public void Save(string path)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(this, Options));
    }
}
