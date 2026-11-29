# HelloWorld - Player Login Greeting Mod

This mod sends a "Hello World!" message to players when they log in.

Version 1.1.2. Requires the .NET 10 SDK and a current ACE server built on .NET 10.

## Changes in 1.1.1

- Build paths are set in your own `HelloWorld.csproj.user` file

## Changes in 1.1.0

- Updated for current ACE: .NET 10 and Harmony 2.4.3
- `ACE.Shared` is no longer needed; the mod uses ACE's built-in mod interface
- Settings are loaded by the new `Settings.cs` when the mod starts
- ACRealms support removed
- Servers on .NET 8 need HelloWorld 1.0.0

## Project Structure

- **HelloWorld.sln** - Solution file (open this in Visual Studio)
- **HelloWorld.csproj** - Project file with all build configuration
- **Mod.cs** - Main mod class entry point
- **PatchClass.cs** - Harmony patches and mod logic
- **Settings.cs** - Settings class, loading and saving
- **GlobalUsings.cs** - Global using statements for ACE/Harmony
- **Meta.json** - Mod metadata
- **Settings.json** - Your mod settings (auto-generated at runtime)

## Configuring Build and Dependency Paths

Set your own paths in a file named `HelloWorld.csproj.user`, next to `HelloWorld.csproj`. The file is yours alone: `.gitignore` should list `*.user` so it is never published.

```xml
<Project>
    <PropertyGroup>
        <ACEPath>C:\YOUR\PATH\TO\ACE\DLL\FOLDER</ACEPath>
        <OutputPath>C:\YOUR\MOD\OUTPUT\PATH\$(AssemblyName)</OutputPath>
    </PropertyGroup>
</Project>
```

| Path | Meaning | Default without the file |
|---|---|---|
| `ACEPath` | Folder holding the ACE server DLL files | `C:\ACE\Server` |
| `OutputPath` | Where the compiled mod is written | `bin\HelloWorld\` in the project folder |

The `$(AssemblyName)` variable is replaced with your project's assembly name (usually the `.csproj` filename without extension).

## Adding Your Own Code

1. Open `PatchClass.cs` and add your Harmony patches and commands
2. Update `Meta.json` with your mod details. Set `RegisterCommands` to `true` if you add commands
3. Build and the DLL will be ready in your output folder

## What This Mod Does

This mod intercepts the `Player.PlayerEnterWorld()` method and sends a "Hello World!" system message to the player when they log in.

## How It Works

The mod uses Harmony to patch the `Player.PlayerEnterWorld()` method:

```csharp
[HarmonyPatch(typeof(Player), nameof(Player.PlayerEnterWorld), new Type[] { })]
[HarmonyPostfix]
public static void OnPlayerEnterWorld(Player __instance)
{
    __instance.SendMessage("Hello World!");
}
```

When a player logs in, they see a "Hello World!" system message that only they receive.

## Extending This Mod

To customize the message or add more functionality:

1. Edit the `OnPlayerEnterWorld` method in `PatchClass.cs`
2. Modify the message string or add additional logic
3. Rebuild with `dotnet build HelloWorld.sln`

## References

- **Harmony Documentation**: https://harmony.pardeike.net/
- **ACE Server**: https://github.com/ACEmulator/ACE
