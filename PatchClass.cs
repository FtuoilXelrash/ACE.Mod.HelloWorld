
namespace HelloWorld;

[HarmonyPatch]
public static class PatchClass
{
    private static Settings settings = new();

    public static void LoadSettings(string modFolder)
    {
        var settingsPath = Path.Combine(modFolder, Settings.FileName);
        settings = new Settings();

        try
        {
            if (File.Exists(settingsPath))
                settings = Settings.Load(settingsPath);
            else
                settings.Save(settingsPath);
        }
        catch (Exception ex)
        {
            ModManager.Log($"Error loading HelloWorld settings, using defaults: {ex.Message}", ModManager.LogLevel.Error);
        }
    }

    [HarmonyPatch(typeof(Player), nameof(Player.PlayerEnterWorld), new Type[] { })]
    [HarmonyPostfix]
    public static void OnPlayerEnterWorld(Player __instance)
    {
        __instance.SendMessage("Hello World!");
    }
}
