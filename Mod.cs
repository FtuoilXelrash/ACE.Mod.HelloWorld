namespace HelloWorld;

public class Mod : IHarmonyMod
{
    private const string HarmonyId = "HelloWorld";

    private readonly Harmony harmony = new(HarmonyId);

    public void Initialize()
    {
        PatchClass.LoadSettings(this.GetFolder());

        harmony.PatchAll(typeof(Mod).Assembly);

        ModManager.Log("HelloWorld started successfully!");
    }

    public void Dispose()
    {
        harmony.UnpatchAll(HarmonyId);

        ModManager.Log("HelloWorld stopped!");
    }
}
