// SPDX-License-Identifier: GPL-3.0-only
using System.Text.Json.Serialization;

namespace Ntscrt.Windows;

internal sealed record SoundSettings(bool Mono, int LowCutHz, int HighCutHz, int CompressionRatio,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool Muted = false)
{
    internal static SoundSettings Television { get; } = new(true, 320, 3900, 4);
    internal static SoundSettings EarlyTelevision { get; } = new(true, 650, 2600, 4);
    internal static SoundSettings FilmPrint { get; } = new(true, 160, 5200, 2);
    internal static SoundSettings Silent { get; } = new(false, 0, 22000, 1, Muted: true);
    internal static SoundSettings WeakReception { get; } = new(true, 650, 2400, 6);
    internal static SoundSettings Vhs { get; } = new(true, 75, 6200, 2);

    internal void Validate()
    {
        if (LowCutHz is < 0 or > 1500 || HighCutHz is < 2000 or > 22000 || CompressionRatio is < 1 or > 12)
            throw new ArgumentException(Localization.T("Ungültige Toneinstellungen."));
    }

    internal string Filter()
    {
        Validate();
        var layout = Mono ? "mono" : "stereo";
        var stages = new List<string> { "aresample=48000:async=1:first_pts=0", $"aformat=channel_layouts={layout}" };
        if (Muted)
        {
            stages.Add("volume=0");
            return string.Join(',', stages);
        }
        if (LowCutHz > 0) stages.Add(FormattableString.Invariant($"highpass=f={LowCutHz}"));
        stages.Add(FormattableString.Invariant($"lowpass=f={HighCutHz}"));
        if (CompressionRatio > 1)
            stages.Add(FormattableString.Invariant($"acompressor=threshold=0.125:ratio={CompressionRatio}:attack=15:release=180"));
        return string.Join(',', stages);
    }
}
