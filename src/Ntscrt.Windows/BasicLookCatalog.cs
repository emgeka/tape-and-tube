// SPDX-License-Identifier: GPL-3.0-only
using System.IO;

namespace Ntscrt.Windows;

internal enum BasicAnalogEffect { None, UsedTape, AntennaGhost, WeakPalReception }

internal sealed record BasicLook(string Id, string DescriptionResource, string? TitleResource = null,
    string? DigitalFormat = null, BasicAnalogEffect AnalogEffect = BasicAnalogEffect.None, string? OriginalName = null,
    HistoricalDisplay Display = HistoricalDisplay.None, FilmCapture Film = FilmCapture.None, PalSettings? Pal = null,
    CrtDisplayProfile? CrtProfile = null)
{
    public LookPreset CreatePreset(string shader)
    {
        var digital = DigitalFormat == null ? null : DigitalCatalog.Find(DigitalFormat);
        var analog = CreateAnalogSettings();
        var useTelevisionChain = digital == null && Display == HistoricalDisplay.None && Film == FilmCapture.None;
        return new("tape-and-tube", analog == null ? 2 : 3, useTelevisionChain && Pal == null, useTelevisionChain,
            CrtProfile?.Shader ?? shader, digital?.Width ?? 320, 3, NtscProcessor.Defaults(),
            CrtProfile == null ? [] : new(CrtProfile.Parameters),
            Renderer: DigitalCatalog.Profile, Digital: digital?.Values, Analog: analog, Display: Display,
            Film: Film == FilmCapture.Kinescope, Capture: Film == FilmCapture.Kinetoscope ? Film : FilmCapture.None, Pal: Pal);
    }

    public static string ReadOriginal(string name)
    {
        using var stream = typeof(BasicLook).Assembly.GetManifestResourceStream($"Ntscrt.Windows.UpstreamLooks.{name}.json")
            ?? throw new FileNotFoundException($"NTSCRT: {name}.json");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private AnalogSettings? CreateAnalogSettings()
    {
        if (AnalogEffect == BasicAnalogEffect.None) return null;
        var catalog = AnalogCatalog.Current;
        var values = catalog.Defaults();
        if (AnalogEffect == BasicAnalogEffect.UsedTape)
        {
            foreach (var (key, value) in catalog.Tapes.Single(tape => tape.Name == "Used").Values)
                values[key] = value;
            values["head_switch"] = 1.5;
            return new(true, false, values);
        }
        if (AnalogEffect == BasicAnalogEffect.WeakPalReception)
        {
            values["signal_strength"] = 0.68;
            values["ghost_level"] = 0.42;
            values["ghost_delay"] = 4.5;
            values["closed_captions"] = 0;
        }
        else
        {
            values["ghost_level"] = 0.24;
            values["ghost_delay"] = 3.0;
        }
        return new(false, true, values);
    }
}

internal static class BasicLookCatalog
{
    private static readonly PalSettings ClearPal = new(PhaseError: 0, DelayLine: true, Noise: 0);

    public static IReadOnlyList<(string Heading, BasicLook[] Looks)> Groups { get; } =
    [
        ("BasicEarlyFilmCategory",
        [
            new("kinetoscope", "KinetoscopeDescription", "KinetoscopeName", Film: FilmCapture.Kinetoscope)
        ]),
        ("BasicEarlyTelevisionCategory",
        [
            new("baird-30", "BairdDescription", "BairdName", Display: HistoricalDisplay.Baird30),
            new("british-405", "British405Description", "British405Name", Display: HistoricalDisplay.British405),
            new("kinescope", "KinescopeDescription", "KinescopeName", Film: FilmCapture.Kinescope)
        ]),
        ("BasicAntennaCategory",
        [
            new("ntscrt-rf-edge-crawl", "BasicRfConsoleDescription", "BasicRfConsoleName",
                OriginalName: "CRT RF edge crawl"),
            new("ntscrt-glitchy-title-screen", "BasicGlitchyTitleDescription", OriginalName: "Glitchy title screen")
        ]),
        ("BasicTelevisionCategory",
        [
            new("pal-television", "BasicPalDescription", "BasicPalName", Pal: ClearPal),
            new("pal-weak-reception", "BasicPalWeakDescription", "BasicPalWeakName",
                AnalogEffect: BasicAnalogEffect.WeakPalReception, Pal: new(PhaseError: 2, DelayLine: false, Noise: 5)),
            new("vhs-crt", "BasicVhsDescription", "BasicVhsName"),
            new("used-vhs", "BasicUsedVhsDescription", "BasicUsedVhsName", AnalogEffect: BasicAnalogEffect.UsedTape),
            new("antenna-ghost", "BasicAntennaGhostDescription", "BasicAntennaGhostName", AnalogEffect: BasicAnalogEffect.AntennaGhost),
            new("ntscrt-clean-vhs", "BasicCleanVhsDescription", OriginalName: "Clean VHS"),
            new("ntscrt-clean-crt", "BasicCleanCrtDescription", OriginalName: "Clean CRT"),
            new("ntscrt-aperture-mask", "BasicApertureMaskDescription", OriginalName: "CRT aperture mask")
        ]),
        ("CrtProfilesLabel", CrtDisplayProfile.Profiles.Select(profile =>
            new BasicLook(profile.Id, profile.DescriptionResource, profile.TitleResource, Pal: ClearPal, CrtProfile: profile)).ToArray()),
        ("BasicCamcorderCategory",
        [
            new("minidv", "BasicMiniDvDescription", DigitalFormat: "minidv")
        ]),
        ("BasicComputerVideoCategory",
        [
            new("cd-rom", "BasicCdRomDescription", DigitalFormat: "cd_rom"),
            new("webcam-2005", "BasicWebcamDescription", DigitalFormat: "webcam")
        ])
    ];
}
