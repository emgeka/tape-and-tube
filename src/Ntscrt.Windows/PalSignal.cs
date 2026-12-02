// SPDX-License-Identifier: GPL-3.0-only
using System.Runtime.InteropServices;

namespace Ntscrt.Windows;

internal sealed record PalSettings(int PhaseError = 1, bool DelayLine = false, int Noise = 2)
{
    internal void Validate()
    {
        if (PhaseError is < 0 or > 2 || Noise is < 0 or > 24)
            throw new ArgumentException(Localization.T("Ungültige PAL-Einstellungen."));
    }
}

internal static class PalSignal
{
    internal const string Library = "tapetube_pal.dll";
    internal const string ComponentKey = "palLibrary";
    internal const string EnvironmentKey = "TAPETUBE_PAL_LIBRARY";
    internal const string Repository = "https://github.com/LMP88959/PAL-CRT";
    private static readonly object LibraryLock = new();

    [DllImport(Library, EntryPoint = "tapetube_pal_process_v1", CallingConvention = CallingConvention.Cdecl)]
    private static extern unsafe int Process(byte* input, byte* output, nuint length, int width, int height,
        uint frame, int phaseError, int delayLine, int noise);

    internal static unsafe PixelFrame Apply(PixelFrame source, PalSettings settings, uint frame, CancellationToken token)
    {
        settings.Validate();
        token.ThrowIfCancellationRequested();
        var pixels = new byte[source.Pixels.Length];
        lock (LibraryLock)
        {
            token.ThrowIfCancellationRequested();
            fixed (byte* input = source.Pixels, output = pixels)
                if (Process(input, output, (nuint)pixels.Length, source.Width, source.Height, frame,
                    settings.PhaseError, settings.DelayLine ? 1 : 0, settings.Noise) != 0)
                    throw new InvalidOperationException(Localization.T("PAL-CRT konnte das Bild nicht verarbeiten."));
        }
        token.ThrowIfCancellationRequested();
        return new(source.Width, source.Height, pixels);
    }
}
