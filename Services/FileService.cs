using MogulManager.Models;
using MogulManager.Properties;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace MogulManager.Services
{
    public class FileService
    {
        private static readonly JsonSerializerOptions _jsonWriteOptions = new()
        {
            WriteIndented = true
        };

        public static (bool success, string path) SearchForGameDirectory()
        {
            string fileName = "MineMogul.exe";

            string[] potentialLocations = new string[]
            {
                @"C:\Program Files (x86)\Steam\steamapps\common\MineMogul",
                @"C:\Program Files\Steam\steamapps\common\MineMogul",
                @"C:\Program Files (x86)\MineMogul",
                @"C:\Program Files\MineMogul"
            };

            // Search each location for the directory and .exe
            foreach (string location in potentialLocations)
            {
                if (Directory.Exists(location) && File.Exists(Path.Combine(location, fileName)))
                {
                    return (true, location);
                }
            }

            return (false, string.Empty);
        }

        public static bool IsBepInExInstalled(string gameDirectory)
        {
            string pluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "plugins");
            if (!Path.Exists(pluginsDirectory)) return false;
            return true;
        }

        public static async Task InstallBepInEx(string gameDirectory)
        {
            var assembly = Assembly.GetExecutingAssembly();
            const string resourceName = "MogulManager.bepinex.zip";

            using (Stream stream = assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException("Failed to load the embedded BepInEx archive."))
            using (ZipArchive zip = new(stream, ZipArchiveMode.Read))
            {
                zip.ExtractToDirectory(gameDirectory, overwriteFiles: true);
            }

            MessageBox.Show("To complete the BepInEx installation, MineMogul has to be started once. As soon as it comes to the Main Menu you can close it and open MogulManager again.", "BepInEx Installation", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ProcessStartInfo startInfo = new()
            {
                FileName = Path.Combine(gameDirectory, "MineMogul.exe"),
                WorkingDirectory = gameDirectory,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            using Process gameProcess = Process.Start(startInfo)
                ?? throw new InvalidOperationException("MineMogul could not be started to finish BepInEx setup.");
            Task exitTask = gameProcess.WaitForExitAsync();
            if (await Task.WhenAny(exitTask, Task.Delay(TimeSpan.FromSeconds(15))) != exitTask)
            {
                if (!gameProcess.HasExited)
                {
                    gameProcess.Kill(entireProcessTree: true);
                    await gameProcess.WaitForExitAsync();
                }
            }
        }

        public static async Task<List<Mod>> LoadMods(string gameDirectory)
        {
            string pluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "plugins");
            string disabledPluginsDirectory = Path.Combine(gameDirectory, "BepInEx", "DisabledPlugins");

            Directory.CreateDirectory(pluginsDirectory);
            Directory.CreateDirectory(disabledPluginsDirectory);

            List<(string directory, bool isEnabled)> modDirectories = Directory.GetDirectories(pluginsDirectory)
                .Select(directory => (directory, true))
                .Concat(Directory.GetDirectories(disabledPluginsDirectory).Select(directory => (directory, false)))
                .ToList();
            List<Mod> mods = new();
            HashSet<string> modNames = new(StringComparer.OrdinalIgnoreCase);

            foreach ((string modDirectory, bool isEnabled) in modDirectories)
            {
                string modJsonPath = Path.Combine(modDirectory, "mod.json");
                Mod mod = File.Exists(modJsonPath)
                    ? await Mod.LoadFromJson(modJsonPath)
                    : await Mod.LoadDefaultInfo(modDirectory);
                string directoryName = Path.GetFileName(modDirectory);

                if (!modNames.Add(mod.Name))
                {
                    throw new InvalidDataException($"A mod named '{mod.Name}' exists in more than one mod directory.");
                }

                if (mod.IsCompliant && !directoryName.Equals(mod.Name, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException($"The mod folder '{directoryName}' does not match the manifest name '{mod.Name}'.");
                }

                mod.IsEnabled = isEnabled;
                mods.Add(mod);
            }

            //Also get mods who's DLLs are directly in the plugins folder
            string[] dllFiles = Directory.GetFiles(pluginsDirectory, "*.dll", SearchOption.TopDirectoryOnly);
            foreach (string dllFile in dllFiles)
            {
                string dllFileName = Path.GetFileName(dllFile).Split('.')[0];
                if (!modNames.Contains(dllFileName))
                {
                    Mod mod = new()
                    {
                        Name = dllFileName,
                        Version = "Unknown",
                        Author = "Unknown",
                        Description = "No mod.json found.",
                        IsEnabled = true,
                        IsCompliant = false,
                        Files = new List<string> { dllFileName },
                        Dependencies = new List<string>(),
                        Conflicts = new List<string>()
                    };
                    mods.Add(mod);
                    modNames.Add(mod.Name);
                }
            }

                return mods;
        }

        public static async Task<bool> DisableMod(ServiceHandler serviceHandler, Mod mod)
        {
            List<Mod> disableOrder = GetDisableOrder(mod, serviceHandler);
            List<string> dependentNames = disableOrder
                .Where(dependent => !dependent.Name.Equals(mod.Name, StringComparison.OrdinalIgnoreCase))
                .Select(dependent => dependent.Name)
                .ToList();

            if (dependentNames.Count > 0)
            {
                string message = $"These mods depend on {mod.Name} and will also be disabled: {string.Join(",\n", dependentNames)}";
                DialogResult result = MessageBox.Show(message, "Disable Dependent Mods", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (result != DialogResult.OK)
                {
                    return false;
                }
            }

            foreach (Mod modToDisable in disableOrder)
            {
                await MoveModFilesAsync(serviceHandler, modToDisable, enable: false);
            }

            return true;
        }

        private static List<Mod> GetDisableOrder(Mod mod, ServiceHandler serviceHandler)
        {
            List<Mod> order = new();
            HashSet<string> visited = new(StringComparer.OrdinalIgnoreCase);

            void Visit(Mod current)
            {
                if (!visited.Add(current.Name))
                {
                    return;
                }

                foreach (Mod dependent in Mod.GetDependentMods(current, serviceHandler).Where(candidate => candidate.IsEnabled))
                {
                    Visit(dependent);
                }

                order.Add(current);
            }

            Visit(mod);
            return order;
        }

        public static async Task EnableMod(ServiceHandler serviceHandler, Mod mod)
        {
            List<string> disabledDependencies = mod.Dependencies
                .Where(dependency => !serviceHandler.Mods.Any(candidate =>
                    candidate.Name.Equals(dependency, StringComparison.OrdinalIgnoreCase) && candidate.IsEnabled))
                .ToList();

            if (disabledDependencies.Count > 0)
            {
                throw new InvalidOperationException($"Enable the following dependencies first: {string.Join(", ", disabledDependencies)}.");
            }

            await MoveModFilesAsync(serviceHandler, mod, enable: true);
        }

        private static async Task MoveModFilesAsync(ServiceHandler serviceHandler, Mod mod, bool enable)
        {
            if(!mod.IsCompliant)
            {
                //await MoveUncompliantModFilesAsync(serviceHandler, mod, true);
                return;
            }

            string pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins");
            string disabledPluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "DisabledPlugins");
            string sourceBaseDirectory = enable ? disabledPluginsDirectory : pluginsDirectory;
            string destinationBaseDirectory = enable ? pluginsDirectory : disabledPluginsDirectory;
            string sourceModDirectory = Path.Combine(sourceBaseDirectory, mod.Name);
            string destinationModDirectory = Path.Combine(destinationBaseDirectory, mod.Name);

            string[] manifestPaths = mod.Files
                .Where(file => Path.GetFileName(file).Equals("mod.json", StringComparison.OrdinalIgnoreCase))
                .ToArray();
            if (manifestPaths.Length != 1 || !manifestPaths[0].Equals("mod.json", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidDataException($"Mod '{mod.Name}' must list root mod.json exactly once in its Files list.");
            }

            string normalizedManifestPath = manifestPaths[0].Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
            string sourceManifestPath = Path.Combine(sourceModDirectory, normalizedManifestPath);
            if (Directory.Exists(destinationModDirectory))
            {
                throw new IOException($"Cannot move mod '{mod.Name}' because its destination folder already exists.");
            }

            string manifestJson = await File.ReadAllTextAsync(sourceManifestPath);
            JsonObject manifest = JsonNode.Parse(manifestJson) as JsonObject
                ?? throw new JsonException($"The mod manifest for '{mod.Name}' must contain a JSON object.");
            manifest[nameof(Mod.IsEnabled)] = enable;

            foreach (string relativePath in mod.Files)
            {
                string normalizedRelativePath = relativePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                string sourceFile = Path.Combine(sourceModDirectory, normalizedRelativePath);
                if (!File.Exists(sourceFile))
                {
                    throw new FileNotFoundException($"Required mod file '{relativePath}' is missing from '{sourceModDirectory}'.", sourceFile);
                }
            }

            List<(string source, string destination)> filesToMove = Directory
                .GetFiles(sourceModDirectory, "*", SearchOption.AllDirectories)
                .Select(source => (source, Path.Combine(destinationModDirectory, Path.GetRelativePath(sourceModDirectory, source))))
                .ToList();

            Directory.CreateDirectory(destinationModDirectory);
            List<(string source, string destination)> movedFiles = new();
            try
            {
                foreach ((string source, string destination) in filesToMove)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                    File.Move(source, destination);
                    movedFiles.Add((source, destination));
                }

                string destinationManifestPath = Path.Combine(destinationModDirectory, normalizedManifestPath);
                await File.WriteAllTextAsync(destinationManifestPath, manifest.ToJsonString(_jsonWriteOptions));
                Directory.Delete(sourceModDirectory, recursive: true);
            }
            catch (Exception operationException)
            {
                List<Exception> rollbackExceptions = new();
                foreach ((string source, string destination) in movedFiles.AsEnumerable().Reverse())
                {
                    try
                    {
                        if (File.Exists(destination))
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(source)!);
                            File.Move(destination, source, overwrite: true);
                        }
                    }
                    catch (Exception rollbackException)
                    {
                        rollbackExceptions.Add(rollbackException);
                    }
                }

                try
                {
                    if (File.Exists(sourceManifestPath))
                    {
                        await File.WriteAllTextAsync(sourceManifestPath, manifestJson);
                    }
                }
                catch (Exception rollbackException)
                {
                    rollbackExceptions.Add(rollbackException);
                }

                if (rollbackExceptions.Count == 0)
                {
                    try
                    {
                        if (Directory.Exists(destinationModDirectory))
                        {
                            Directory.Delete(destinationModDirectory, recursive: true);
                        }
                    }
                    catch (Exception rollbackException)
                    {
                        rollbackExceptions.Add(rollbackException);
                    }
                }

                if (rollbackExceptions.Count > 0)
                {
                    throw new AggregateException($"Moving mod '{mod.Name}' failed and rollback was incomplete.",
                        new[] { operationException }.Concat(rollbackExceptions));
                }

                throw;
            }

            mod.IsEnabled = enable;
        }

        /*
        public static async Task MoveUncompliantModFilesAsync(ServiceHandler serviceHandler, Mod mod, bool enable)
        {
            string pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins");
            string disabledPluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "DisabledPlugins");
            string sourceBaseDirectory = enable ? disabledPluginsDirectory : pluginsDirectory;
            string destinationBaseDirectory = enable ? pluginsDirectory : disabledPluginsDirectory;
            string sourceModDirectory = Path.Combine(sourceBaseDirectory, mod.Name);
            string destinationModDirectory = Path.Combine(destinationBaseDirectory, mod.Name);
            if (!Directory.Exists(sourceModDirectory))
            {
                throw new DirectoryNotFoundException($"The source directory '{sourceModDirectory}' does not exist.");
            }
            if (Directory.Exists(destinationModDirectory))
            {
                throw new IOException($"Cannot move mod '{mod.Name}' because its destination folder already exists.");
            }
            Directory.Move(sourceModDirectory, destinationModDirectory);
        }
        */

        public static List<string> DecodeRelativePaths(List<string> Files, string pluginsDirectory)
        {
            List<string> paths = new List<string>();

            foreach (string filePath in Files)
            {
                paths.Add(Path.Combine(pluginsDirectory, filePath));
            }

            return paths;
        }

        public static async Task<(bool success, string message, Mod? newMod)> InstallMod(string modZipPath, ServiceHandler serviceHandler)
        {
            string tempExtractPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());

            try
            {
                ZipFile.ExtractToDirectory(modZipPath, tempExtractPath);

                string modJsonPath = Path.Combine(tempExtractPath, "mod.json");
                if (!File.Exists(modJsonPath))
                {
                    return (false, "mod.json not found at the root of the mod ZIP.", null);
                }

                Mod newMod = await Mod.LoadFromJson(modJsonPath).ConfigureAwait(false);
                if (!newMod.IsCompliant)
                {
                    return (false, "The manifest marks this mod as non-compliant.", null);
                }
                if (string.IsNullOrWhiteSpace(newMod.Name)
                    || newMod.Name is "." or ".."
                    || Path.GetFileName(newMod.Name) != newMod.Name
                    || newMod.Name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                {
                    return (false, "The mod manifest contains an invalid mod name.", null);
                }
                if (newMod.Files is null || newMod.Dependencies is null || newMod.Conflicts is null)
                {
                    return (false, "The mod manifest must provide valid Files, Dependencies, and Conflicts lists.", null);
                }
                if (newMod.Files.Count(file => file.Equals("mod.json", StringComparison.OrdinalIgnoreCase)) != 1)
                {
                    return (false, "The Files list must contain root mod.json exactly once.", null);
                }
                if (serviceHandler.Mods.Any(installed => installed.Name.Equals(newMod.Name, StringComparison.OrdinalIgnoreCase)))
                {
                    return (false, "A mod with the same name is already installed.", null);
                }

                List<string> conflictingMods = serviceHandler.Mods
                    .Where(installed => newMod.Conflicts.Contains(installed.Name, StringComparer.OrdinalIgnoreCase)
                        || installed.Conflicts.Contains(newMod.Name, StringComparer.OrdinalIgnoreCase))
                    .Select(installed => installed.Name)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                if (conflictingMods.Count > 0)
                {
                    return (false, $"The mod is not compatible with one or more installed mods: {string.Join(",\n", conflictingMods)}", null);
                }

                List<string> missingDependencies = newMod.Dependencies
                    .Where(dependency => !serviceHandler.Mods.Any(installed =>
                        installed.Name.Equals(dependency, StringComparison.OrdinalIgnoreCase)))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
                if (missingDependencies.Count > 0)
                {
                    return (false, $"The mod requires the following dependencies to be installed: {string.Join(",\n", missingDependencies)}", null);
                }

                string pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins");
                string disabledPluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "DisabledPlugins");
                string modDirectory = Path.Combine(pluginsDirectory, newMod.Name);
                if (Directory.Exists(modDirectory) || Directory.Exists(Path.Combine(disabledPluginsDirectory, newMod.Name)))
                {
                    return (false, "A mod folder with the same name already exists.", null);
                }

                List<(string source, string destination)> filesToCopy = new();
                foreach (string relativePath in newMod.Files)
                {
                    string normalizedRelativePath = relativePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                    string sourceFile = Path.Combine(tempExtractPath, normalizedRelativePath);
                    if (!File.Exists(sourceFile))
                    {
                        return (false, $"Required file '{relativePath}' was not found in the mod ZIP.", null);
                    }

                    filesToCopy.Add((sourceFile, Path.Combine(modDirectory, normalizedRelativePath)));
                }

                Directory.CreateDirectory(modDirectory);
                try
                {
                    foreach ((string source, string destination) in filesToCopy)
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
                        File.Copy(source, destination);
                    }
                }
                catch (Exception installException)
                {
                    try
                    {
                        Directory.Delete(modDirectory, recursive: true);
                    }
                    catch (Exception cleanupException)
                    {
                        throw new AggregateException("Mod installation failed and the partial install could not be removed.", installException, cleanupException);
                    }

                    throw;
                }

                newMod.IsEnabled = true;
                return (true, "Mod installed successfully.", newMod);
            }
            finally
            {
                if (Directory.Exists(tempExtractPath))
                {
                    try
                    {
                        Directory.Delete(tempExtractPath, recursive: true);
                    }
                    catch
                    {
                        // Keep temporary cleanup failures from masking the installation result.
                    }
                }
            }
        }

        public static Task<(bool success, string message)> DeleteMod(Mod mod, ServiceHandler serviceHandler)
        {
            try
            {
                string pluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "plugins", mod.Name);
                string disabledPluginsDirectory = Path.Combine(serviceHandler.GameDirectory, "BepInEx", "DisabledPlugins", mod.Name);
                bool enabledExists = Directory.Exists(pluginsDirectory);
                bool disabledExists = Directory.Exists(disabledPluginsDirectory);

                if (enabledExists == disabledExists)
                {
                    throw new InvalidOperationException(enabledExists
                        ? $"Mod '{mod.Name}' exists in both enabled and disabled directories; refusing to delete an ambiguous installation."
                        : $"Mod directory for '{mod.Name}' was not found.");
                }

                Directory.Delete(enabledExists ? pluginsDirectory : disabledPluginsDirectory, recursive: true);
                return Task.FromResult((true, "Mod deleted successfully."));
            }
            catch (Exception ex)
            {
                return Task.FromResult((false, $"Failed to delete mod: {ex.Message}"));
            }
        }

        
    }
}
