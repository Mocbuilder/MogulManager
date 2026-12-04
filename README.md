# MogulManager

MogulManager is a desktop mod manager for MineMogul. It can install BepInEx, install, en- and disable and remove compliant mods from the game as well as manage Dependencies and Conflicts between mods.

## Contents

- [For Normal Mod Users](#for-normal-mod-users)
  - [Install MogulManager](#install-mogulmanager)
  - [First-Time Setup](#first-time-setup)
    - [Select MineMogul](#select-minemogul)
    - [Install BepInEx](#install-bepinex)
  - [Using MogulManager](#using-mogulmanager)
    - [Install a Mod](#install-a-mod)
    - [Enable or Disable a Mod](#enable-or-disable-a-mod)
  - [Mod States](#mod-states)
    - [Compliant Mods](#compliant-mods)
    - [Non-Compliant Mods](#non-compliant-mods)
  - [Where Files Are Stored](#where-files-are-stored)
  - [Troubleshooting](#troubleshooting)
    - [A Mod Fails to Install](#a-mod-fails-to-install)
    - [A Mod Cannot Be Disabled](#a-mod-cannot-be-disabled)
    - [The Mod List Is Missing a Mod](#the-mod-list-is-missing-a-mod)
- [For Modders](#for-modders)
  - [Creating a MogulManager-Compliant Mod](#creating-a-mogulmanager-compliant-mod)
  - [mod.json Reference](#modjson-reference)
    - [Files Property Rules](#files-property-rules)
  - [Example Package](#example-package)
  - [Dependencies and Conflicts](#dependencies-and-conflicts)
    - [Dependencies](#dependencies)
    - [Conflicts](#conflicts)
  - [Packaging and Distribution](#packaging-and-distribution)
- [Building from Source](#building-from-source)
  - [Requirements](#requirements)
  - [Build and Run](#build-and-run)
- [License and Credits](#license-and-credits)
- [AI Disclaimer](#ai-disclaimer)

# For Normal Mod Users

## Install MogulManager

1. Download the latest release from the Github release page.
2. Run the installer and follow the prompts. The default installation path is `%LOCALAPPDATA%\MogulManager`.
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

This is done because BepInEx needs to run once to create its configuration files and folders.

## Using MogulManager

### Install a Mod

1. Select **Install Mod**.
2. Choose a `.zip` file containing a MogulManager-compliant mod package.
3. Wait for the compatibility checks to finish.

A compliant package must contain a root `mod.json`, set `IsCompliant` to `true`, and list root `mod.json` exactly once in `Files`. Every path in `Files` must exist in the archive. MogulManager checks the manifest, duplicate installation, conflicts, and dependencies and verifies all declared files before copying.

After a successful installation, MogulManager adds the mod to the mod table.

### Enable or Disable a Mod

The **Enabled** column controls mod state.
Only compliant mods can be enabled or disabled through MogulManager. Toggling moves the entire mod folder, including files created after installation, between these locations. If a mod is required by enabled mods, disabling it shows a confirmation listing the dependents. Confirming disables the enabled dependents first, then the selected mod; cancelling leaves them enabled. A mod cannot be enabled until its dependencies are enabled.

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

The mod either lacks a valid `mod.json` or its manifest marks `IsCompliant` as `false`. A compliant package must list every archive file intended for installation in `Files`; state toggles move the entire installed mod folder, including extra or runtime-generated files.

### The Mod List Is Missing a Mod

Close MogulManager and verify the mod's location. Compliant and fallback mods must be inside individual directories under `BepInEx\plugins` or `BepInEx\DisabledPlugins`. A ZIP archive or a loose DLL placed somewhere else will not be discovered.

# For Modders

## Creating a MogulManager-Compliant Mod

A compliant package is a ZIP archive with `mod.json` at the archive root. The JSON manifest describes the package and lists the files MogulManager must install; state toggles move the complete installed mod folder.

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
| `IsEnabled` | boolean | Recommended | Stored state updated when toggling. When loading installed mods, MogulManager determines the actual state from whether the mod folder is under `plugins` or `DisabledPlugins`. |
| `IsCompliant` | boolean | Yes | Set to `true` to allow MogulManager installation and state management. |
| `Files` | string array | Yes | Relative archive and plugin-directory paths installed and validated by MogulManager. State toggles move the complete mod folder, including files not listed here. |
| `Dependencies` | string array | Recommended | Exact `Name` values of mods that must be installed. |
| `Conflicts` | string array | Recommended | Exact `Name` values of incompatible mods. |

Empty lists are valid for `Dependencies` and `Conflicts`. A compliant mod's `Files` list must contain root `mod.json` exactly once.

### Files Property Rules

- Use ZIP-relative paths.
- Use forward slashes or backslashes as path separators; MogulManager normalizes both.
- Include root `mod.json` exactly once in `Files`; installation and state toggles require it in the mod directory.
- Paths are not automatically added to `Files` based on ZIP contents.
- Every file listed by `Files` must exist in the archive before installation begins.
- Nested paths are supported and will be recreated under the mod folder.

For example, `assets\textures\coconut.png` is stored as:

```text
[MineMogul's Install Directory]\MineMogul\BepInEx\plugins\Example Mod\assets\textures\coconut.png
```

## Example Package

The repository includes a working* sample (zipped and raw) under:

```text
Examples\ExampleMod\
```

Building the project creates `Examples\ExampleMod.zip` automatically.

*The example mod is functional in MogulManager but does not provide any modding or BepInEx loading functionality.
## Dependencies and Conflicts

Dependency and conflict values must exactly match the `Name` property of other mods.

### Dependencies

Before installation, MogulManager reads `Dependencies` and checks the current mod list for each exact name.
Installation is rejected when one or more dependencies are not installed; enabled and disabled installed mods both satisfy this installation check. However, a mod cannot be enabled while any of its dependencies are disabled.

### Conflicts

A conflict can be declared by either mod. MogulManager checks both:

- The new mod's `Conflicts` list against installed mod names.
- Installed mods' `Conflicts` lists against the new mod name.

Installation is rejected if a conflict is found. MogulManager reports the conflicting mod names in the error dialog.

## Packaging and Distribution

To publish a mod:

1. Compile the plugin as a BepInEx plugin.
2. Place `mod.json` at the ZIP root.
3. Add the DLL and every required asset to the archive.
4. List the DLL, assets, and `mod.json` in `Files`.
5. Use exact names (must match the `Name` property of other mods) for `Dependencies` and `Conflicts`.
6. ZIP the contents, not any containing folder itself (mod.json must be at the root).
7. Test the archive with MogulManager in a clean MineMogul installation.

MogulManager reads only `mod.json` from the ZIP root for installation and compatibility checks.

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

The build packs `Examples\ExampleMod` into `Examples\ExampleMod.zip` and, unless `BuildInstaller=false` is passed, publishes the current Release build for `win-x86` before compiling the installer. Installer generation requires Inno Setup at `D:\Inno Setup 6\ISCC.exe` and uses the paths configured in `Installer\MogulManager_Installer_Script.iss`.

# License and Credits

- MogulManager is licensed under the GNU General Public License v3.0. See `LICENSE.txt` for the complete license.

- The pre-packaged BepInEx archive included with MogulManager is attributed to RBNebula on Nexusmods and merely distributed without further modification. See the mod here: https://www.nexusmods.com/minemogul/mods/71

- BepInEx (here specifically Version 5.4.23.5) is developed by the BepInEx Team and is licensed under the GNU LGPL 2.1 and therefore merely distributed as part of another project (RBNebula's pre-packaged version). See the BepInEx license file under `ThirdPartyLicenses/BepInEx` for the complete license. The BepInEx Team is not affiliated with this project. Source code is available at: https://github.com/BepInEx/BepInEx

- BepInEx ConfigurationManager comes pre-packaged with RBNebula's BepInEx archive and is developed by the BepInEx Team. It is licensed under the GNU LGPL 3.0 and therefore merely distributed as part of another project (RBNebula's pre-packaged version). See the ConfigurationManager license file under `ThirdPartyLicenses/BepInEx/ConfigurationManager` for the complete license. The BepInEx Team is not affiliated with this project. Source code is available at: https://github.com/BepInEx/BepInEx.ConfigurationManager

- The "MM" Icon is property of MineMogul and its developers and is used here merely because of the matching initials. I do not claim ownership of the MineMogul icon or its assets.

- The larger "MogulManager" Logo was created by me but inspired by and contains parts of the MineMogul logo and I do not claim ownership of the original MineMogul logo or its assets, merely my edited version.

# AI Disclaimer

No Generative AI was used in the creation of this project. Existing assets and third-party components remain subject to their respective licenses and attributions.