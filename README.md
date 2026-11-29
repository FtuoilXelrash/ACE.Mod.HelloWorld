# HelloWorld - Player Login Greeting Mod

This mod sends a "Hello World!" message to players when they log in.

Version 1.1.0. Requires the .NET 10 SDK and a current ACE server built on .NET 10.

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

The project is configured for a specific directory structure. If your paths differ, you'll need to update the `.csproj` file.

### Current Configuration

The `.csproj` file contains these key paths:

```xml
<!-- Where ACE DLL dependencies are located -->
<ACEPath>D:\DEV\ACE SERVER\ACE-CONTRIB\ACE-master\Source\ACE.Server\bin\x64\Debug\net10.0</ACEPath>

<!-- Where compiled DLLs are output -->
<OutputPath>D:\DEV\ACE SERVER\ACHARD-TEST\MODS\$(AssemblyName)</OutputPath>
```

### Changing the Dependency Path (ACE DLLs)

If your ACE DLLs are in a different location:

1. Open `HelloWorld.csproj` in a text editor
2. Find the `<PropertyGroup>` section with `<ACEPath>`
3. Update the path to where your ACE assemblies are located:

```xml
<PropertyGroup>
    <ACEPath>D:\YOUR\PATH\TO\ACE\DLL\FOLDER</ACEPath>
</PropertyGroup>
```

### Changing the Build Output Path

If you want compiled DLLs to go to a different folder:

1. Open `HelloWorld.csproj` in a text editor
2. Find the `<PropertyGroup>` section with `<OutputPath>`
3. Change it to your desired output location:

```xml
<OutputPath>D:\YOUR\MOD\OUTPUT\PATH\$(AssemblyName)</OutputPath>
```

The `$(AssemblyName)` variable will be replaced with your project's assembly name (usually the `.csproj` filename without extension).

**For example:**
- `D:\TEMP\Mods\$(AssemblyName)` → outputs to `D:\TEMP\Mods\HelloWorld\`
- `C:\MyMods\$(AssemblyName)` → outputs to `C:\MyMods\HelloWorld\`

## Adding Your Own Code

1. Open `PatchClass.cs` and add your Harmony patches and commands
2. Update `Meta.json` with your mod details. Set `RegisterCommands` to `true` if you add commands
3. Build and the DLL will be ready in `D:\DEV\ACE SERVER\ACHARD-TEST\MODS\{ModName}\`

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
