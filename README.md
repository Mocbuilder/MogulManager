# MogulManager

MogulManager is a Windows desktop mod manager for MineMogul. It helps users select the MineMogul installation directory, install BepInEx, install compatible mod archives, enable or disable compliant mods, and remove mods from the game.

MogulManager is built with C#, .NET 9, and Windows Forms.

## Contents

- [For Normal Mod Users](#for-normal-mod-users)
  - [Requirements](#requirements)
  - [Install MogulManager](#install-mogulmanager)
  - [First-Time Setup](#first-time-setup)
  - [Using MogulManager](#using-mogulmanager)
  - [Mod States](#mod-states)
  - [Where Files Are Stored](#where-files-are-stored)
  - [Troubleshooting](#troubleshooting)
- [For Modders](#for-modders)
  - [Creating a MogulManager-Compliant Mod](#creating-a-mogulmanager-compliant-mod)
  - [mod.json Reference](#modjson-reference)
  - [Example Package](#example-package)
  - [Dependencies and Conflicts](#dependencies-and-conflicts)
  - [BepInEx Plugin Requirements](#bepinex-plugin-requirements)
  - [Packaging and Distribution](#packaging-and-distribution)
  - [Testing a Mod Package](#testing-a-mod-package)
- [Building from Source](#building-from-source)
- [Project Structure](#project-structure)
- [License and Credits](#license-and-credits)

# For Normal Mod Users

## Install MogulManager

1. Download the latest release from the Github release page.
2. Run the installer and follow the prompts. The default installation path is `C:\Program Files\MogulManager`.
3. Launch MogulManager from the Start menu or desktop shortcut.

## First-Time Setup

### Select MineMogul

On first launch, MogulManager asks for the MineMogul game directory. It can automatically detect these standard locations:

- `C:\Program Files (x86)\Steam\steamapps\common\MineMogul`
- `C:\Program Files\Steam\steamapps\common\MineMogul`
- `C:\Program Files (x86)\MineMogul`
- `C:\Program Files\MineMogul`

If MineMogul is installed elsewhere, use the folder browser and select `MineMogul.exe`. MogulManager validates the folder by checking for that executable. The selected directory is saved in MogulManager's configuration file. For an installed/Release build, that file is `%LOCALAPPDATA%\MogulManager\appsettings.json`; a Debug build uses the application's output directory.

### Install BepInEx

If the selected directory does not contain `BepInEx\plugins`, MogulManager asks whether to install its packaged BepInEx build. Accepting the prompt:

1. Extracts BepInEx into the MineMogul directory.
2. Starts `MineMogul.exe` in hidden mode so BepInEx can initialize.
3. Attempts to close the MineMogul process after approximately 15 seconds.
4. Returns the user to MogulManager after setup.

## Using MogulManager

### Install a Mod

1. Select **Install Mod**.
2. Choose a `.zip` file containing a MogulManager-compliant mod package.
3. Wait for the compatibility checks to finish.

A compliant package must contain a root `mod.json`, and every file declared in its `Files` list must exist inside the archive. MogulManager checks conflicts and dependencies before copying any files.

After a successful installation, MogulManager adds the mod to the mod table.

### Enable or Disable a Mod

The **Enabled** column controls mod state.

- Checked: the mod's files are in `BepInEx\plugins` and can be discovered by BepInEx.
- Unchecked: the mod's files are moved to `BepInEx\DisabledPlugins`.

Only compliant mods can be enabled or disabled through MogulManager. Disabling a mod that is required by another installed mod displays a warning. The dependent mods are not automatically moved unless you confirm the operation and then disable them separately or accept MogulManager's warning flow.

### Refresh the Mod List

Use the refresh button to rescan `BepInEx\plugins` and `BepInEx\DisabledPlugins` and reload the mod list from disk.

### Delete a Mod

1. Select one or more compliant mod rows.
2. Select **Delete Mod**.
3. Review any warning about mods that depend on the selected mod, then confirm deletion.

MogulManager deletes the selected mod directory from `BepInEx\plugins` if enabled, or `BepInEx\DisabledPlugins` if disabled. A dependency warning does not automatically delete dependent mods. Non-compliant mods cannot be deleted through this workflow. Close MineMogul before deleting mods.

## Mod States

### Compliant Mods

A compliant mod has a `mod.json` inside its plugin directory. MogulManager reads its name, version, author, description, files, dependencies, and conflicts. It can install, enable, disable, and display these mods.

### Non-Compliant Mods

A mod is considered non-compliant when it is missing `mod.json` or fails the package requirements. MogulManager can still discover a mod folder in `BepInEx\plugins` or `BepInEx\DisabledPlugins` if it has no manifest, but it:

- Uses the folder name as the mod name.
- Shows `Unknown` for version and author.
- Shows `No description available.` as the description.
- Cannot be enabled or disabled through MogulManager.
- Cannot be deleted by the normal compliant-mod delete workflow.

Files placed directly in `BepInEx\plugins` are not discovered as individual mod entries; a mod directory is required for the file-based mod list.

## Where Files Are Stored

| Location | Purpose |
| --- | --- |
| Selected MineMogul directory | Game installation |
| `BepInEx\plugins` | Enabled plugin folders |
| `BepInEx\DisabledPlugins` | Plugin folders moved by MogulManager when a mod is disabled |
| `%LOCALAPPDATA%\MogulManager\appsettings.json` | Game-directory configuration for installed/Release builds; Debug builds use the application output directory |

The manager does not maintain a separate central mod database. It discovers installed compliant mods by reading `mod.json` files and discovers fallback mod folders when no manifest is present.

## Troubleshooting

### A Mod Fails to Install

Check the following:

- The ZIP contains `mod.json` at the archive root.
- Every path listed in `Files` exists in the ZIP.
- The mod's dependencies are already installed.
- The mod does not conflict with an installed mod.

### A Mod Cannot Be Disabled

The mod either lacks a valid `mod.json` or its manifest marks `IsCompliant` as `false`. A compliant package must provide a complete `Files` list that includes every file MogulManager is expected to move.

### The Mod List Is Missing a Mod

Close MogulManager and verify the mod's location. Compliant and fallback mods must be inside individual directories under `BepInEx\plugins` or `BepInEx\DisabledPlugins`. A ZIP archive or a loose DLL placed somewhere else will not be discovered.

# For Modders

## Creating a MogulManager-Compliant Mod

A compliant package is a ZIP archive with `mod.json` at the archive root. The JSON manifest describes the package and lists all files MogulManager must install or move.

Recommended package structure:

```text
ExampleMod.zip
|
+-- mod.json
+-- ExampleMod.dll
+-- assets
|   \-- content.pkg
\-- config
    \-- settings.json
```

The mod directory name is set by the manifest's `Name`. MogulManager extracts listed files under:

```text
BepInEx\plugins\<Name>\
```

For example, a package whose `Name` is `Example Mod` installs into `BepInEx\plugins\Example Mod\`.

## mod.json Reference

The manifest is JSON with these properties:

| Property | Type | Required | Description |
| --- | --- | --- | --- |
| `Name` | string | Yes | Unique mod name and plugin folder name. Dependency and conflict references use this exact name. |
| `Version` | string | Recommended | Displayed mod version. MogulManager does not perform semantic-version checks. |
| `Author` | string | Recommended | Displayed mod author. |
| `Description` | string | Recommended | Displayed mod description. |
| `IsEnabled` | boolean | Recommended | Intended enabled state. MogulManager writes `true` or `false` when toggling the mod. |
| `IsCompliant` | boolean | Yes | Set to `true` to allow MogulManager installation and state management. |
| `Files` | string array | Yes | Relative archive and plugin-directory paths managed by MogulManager. |
| `Dependencies` | string array | Recommended | Exact `Name` values of mods that must be installed. |
| `Conflicts` | string array | Recommended | Exact `Name` values of incompatible mods. |

An empty list is valid for `Dependencies`, and `Conflicts`, but `Files` always needs to contain atleast the mod.json path if the mod is compliant.

### Files Property Rules

- Use ZIP-relative paths.
- Use forward slashes or backslashes as path separators; MogulManager normalizes both.
- Include `mod.json` in `Files` if MogulManager should copy it into the plugin directory. The manifest is already read from the ZIP root, but state toggles require it to be found in the destination plugin folder.
- Paths are not automatically added to `Files` based on directory contents.
- Every file listed by `Files` must exist in the archive during installation.
- Missing files stop installation and cause MogulManager to remove a newly created mod directory if one was started.
- Nested paths are supported and will be recreated under the mod folder.

For example, `assets\textures\logo.png` is stored as:

```text
BepInEx\plugins\Example Mod\assets\textures\logo.png
```

## Example Package

The repository includes a working sample (zipped and raw) under:

```text
Examples\ExampleMod\
```

Building the project creates `Examples\ExampleMod.zip` automatically.

## Dependencies and Conflicts

Dependency and conflict values must exactly match the `Name` property of other mods.

### Dependencies

Before installation, MogulManager reads `Dependencies` and checks the current mod list for each exact name.

```json
"Dependencies": [
  "Shared Library",
  "Content Framework"
]
```

Installation is rejected when one or more dependencies are absent. MogulManager considers both enabled and disabled discovered mods in the dependency check behavior implemented by `ServiceHandler.Mods`.

### Conflicts

A conflict can be declared by either mod. MogulManager checks both:

- The new mod's `Conflicts` list against installed mod names.
- Installed mods' `Conflicts` lists against the new mod name.

```json
"Conflicts": [
  "Old Reimplementation"
]
```

Installation is rejected if a conflict is found. MogulManager reports the conflicting mod names in the error dialog.

## BepInEx Plugin Requirements

MogulManager does not compile or modify plugin code. The plugin DLL must be compatible with the MineMogul version and the BepInEx version provided or installed for the game.

A typical BepInEx plugin contains a BepInPlugin metadata declaration, such as:

```csharp
[BepInPlugin("example.mod", "Example Mod", "1.0.0")]
public class ExamplePlugin : BaseUnityPlugin
{
}
```

MogulManager only manages files. It does not currently validate Unity compatibility, DLL architecture, BepInEx metadata, API versions, or plugin startup errors.

Place compiled plugin DLLs and their runtime assets inside the package and declare every required file in `Files`.

## Packaging and Distribution

To publish a mod:

1. Compile the plugin as a BepInEx plugin.
2. Place `mod.json` at the ZIP root.
3. Add the DLL and every required asset to the archive.
4. List the DLL, assets, and `mod.json` in `Files`.
5. Use exact, stable names in `Dependencies` and `Conflicts`.
6. ZIP the contents, not the containing `ExampleMod` folder itself.
7. Test the archive with MogulManager in a clean MineMogul installation.

Do not place nested `mod.json` files without also designing a matching `Files` path. MogulManager reads only `mod.json` from the ZIP root for installation and compatibility checks.

## Testing a Mod Package

Test these cases before release:

- Install the ZIP through MogulManager and confirm all files are present.
- Launch MineMogul and verify the plugin loads.
- Disable the mod through MogulManager and confirm it moves to `BepInEx\DisabledPlugins`.
- Re-enable the mod and confirm it returns to `BepInEx\plugins`.
- Test missing dependencies.
- Test both directions of declared conflicts.
- Test an archive with missing declared files.
- Test a package with nested file paths.

# Building from Source

## Requirements

- Windows
- Visual Studio 2022 or newer with the .NET desktop development workload
- .NET 9 SDK
- Windows Forms support

## Build and Run

Open `MogulManager.sln` in Visual Studio and run the `MogulManager` project, or use .NET CLI:

```powershell
dotnet restore MogulManager.sln
dotnet build MogulManager.sln
dotnet run --project MogulManager.csproj
```

The project targets:

```text
net9.0-windows
```

and has `UseWindowsForms` enabled.

The build packs `Examples\ExampleMod` into `Examples\ExampleMod.zip` after a successful build.

## Configuration File

At runtime, MogulManager reads and writes `appsettings.json`. Installed/Release builds use `%LOCALAPPDATA%\MogulManager\appsettings.json`, while Debug builds use the application's output directory. The installer places the application and its initial configuration file in `%LOCALAPPDATA%\MogulManager`, matching the Release configuration path.

The selected MineMogul directory is stored under:

```json
{
  "Appsettings": {
    "gameDirectory": "C:\\Path\\To\\MineMogul"
  }
}
```

Keep valid JSON syntax and preserve Windows path escaping. MogulManager's configuration code writes this file when the game directory changes.

# License and Credits

MogulManager is licensed under the GNU General Public License v3.0. See `LICENSE.txt` for the complete license.

BepInEx is developed by the BepInEx Team. The pre-packaged BepInEx archive included with MogulManager is attributed to RBNebula on Nexusmods.

The "MM" Icon is property of MineMogul and its developers and is used here merely because of the matching initials. I do not claim ownership of the MineMogul icon or its assets.

The larger "MogulManager" Logo was created by me but inspired by and contains parts of the MineMogul logo and I do not claim ownership of the original MineMogul logo or its assets, merely my edited version.

# AI Disclaimer

No AI-generated content was used in the creation of this project. All code and assets were created by me or their attributed owners.