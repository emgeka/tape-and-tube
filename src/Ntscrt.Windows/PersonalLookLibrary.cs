// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Ntscrt.Windows;

internal static class PersonalLookLibrary
{
    internal const int MaxNameLength = 80;
    internal static string Folder => Path.Combine(Path.GetDirectoryName(Localization.PreferencesPath)!, "looks");

    internal static string? NormalizeName(string? name)
    {
        var trimmed = name?.Trim().Normalize();
        return trimmed is { Length: > 0 and <= MaxNameLength } && !trimmed.Any(char.IsControl) ? trimmed : null;
    }

    private static string FilePath(string folder, string name)
    {
        var normalized = NormalizeName(name) ?? throw new ArgumentException(Localization.T("Ungültiger Lookname."));
        var key = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalized.ToUpperInvariant())));
        return Path.Combine(folder, key + ".json");
    }

    internal static bool Exists(string folder, string name) => File.Exists(FilePath(folder, name));

    internal static void Save(string folder, LookPreset look, bool replace)
    {
        if (look.Name == null) throw new ArgumentException(Localization.T("Ungültiger Lookname."), nameof(look));
        var path = FilePath(folder, look.Name);
        var bytes = Encoding.UTF8.GetBytes(look.ToJson());
        if (bytes.Length > LookPreset.MaxFileBytes) throw new InvalidDataException(Localization.T("Preset ist zu groß."));
        Directory.CreateDirectory(folder);
        var temporary = Path.Combine(folder, Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            File.WriteAllBytes(temporary, bytes);
            File.Move(temporary, path, overwrite: replace);
        }
        finally
        {
            if (File.Exists(temporary)) File.Delete(temporary);
        }
    }

    internal static IReadOnlyList<LookPreset> Read(string folder, IEnumerable<string> shaders)
    {
        if (!Directory.Exists(folder)) return [];
        var looks = new List<LookPreset>();
        foreach (var path in Directory.EnumerateFiles(folder, "*.json"))
        {
            try
            {
                if (new FileInfo(path).Length > LookPreset.MaxFileBytes) continue;
                var preset = LookPreset.Parse(File.ReadAllText(path), shaders);
                if (preset.Kind == "tape-and-tube" && NormalizeName(preset.Name) is { } name)
                    looks.Add(preset with { Name = name });
            }
            catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException or JsonException or ArgumentException)
            {
                Trace.TraceWarning("Personal look could not be read: {0}", ex.Message);
            }
        }
        return looks.OrderBy(look => look.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
    }
}
