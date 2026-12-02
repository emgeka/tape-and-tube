// SPDX-License-Identifier: GPL-3.0-only
using System.Numerics;

namespace Ntscrt.Windows;

internal static class KinetoscopeFilm
{
    private const int Width = 480;
    private const int Height = 360;
    private static readonly SourceCrop ApertureCrop = new("4:3");

    internal static RenderResult Render(PixelFrame source, SourceCrop? crop, OutputSettings canvas,
        int sampleIndex, CancellationToken token, bool preservePicture)
    {
        var cropped = crop?.Apply(source) ?? source;
        var picture = preservePicture ? cropped : ApertureCrop.Apply(cropped);
        var film = new OutputSettings(Width, Height);
        var raster = OutputComposer.Compose(picture, film.Geometry(picture.Width, picture.Height));
        var pixels = new byte[raster.Pixels.Length];
        var seed = FilmNoise.Hash((uint)sampleIndex + 1894);
        // Film weave and exposure are tied to the sampled picture so seeks and exports agree.
        var shiftX = (int)(seed % 5) - 2;
        var shiftY = (int)((seed >> 8) % 7) - 3;
        var exposure = 0.97f + 0.06f * (seed >> 24) / 255;
        var dustX = (int)(FilmNoise.Hash(seed + 1) % Width);
        var dustY = (int)(FilmNoise.Hash(seed + 2) % Height);
        var addDust = seed % 3 == 0;

        Parallel.For(0, Height, new ParallelOptions { CancellationToken = token,
            MaxDegreeOfParallelism = Math.Min(4, Environment.ProcessorCount) }, y =>
        {
            var sourceRow = Math.Clamp(y + shiftY, 0, Height - 1) * Width;
            var vertical = (y + 0.5f) / (Height / 2f) - 1;
            for (var x = 0; x < Width; x++)
            {
                var offset = (y * Width + x) * 4;
                var horizontal = (x + 0.5f) / (Width / 2f) - 1;
                var radius = new Vector2(horizontal, vertical).LengthSquared();
                var aperture = Math.Clamp((0.93f - radius) * 24, 0, 1);
                var vignette = 1 - 0.35f * radius;
                var input = (sourceRow + Math.Clamp(x + shiftX, 0, Width - 1)) * 4;
                var luma = (19 * raster.Pixels[input] + 183 * raster.Pixels[input + 1] + 54 * raster.Pixels[input + 2]) >> 8;
                var grain = (int)(FilmNoise.Hash(seed ^ (uint)offset) >> 27) - 15;
                var print = Math.Clamp((luma - 20) * 1.17f, 0, 245);
                var level = print * vignette * exposure + grain;
                if (addDust && Math.Abs(x - dustX) + Math.Abs(y - dustY) < 3) level -= 55;
                pixels[offset] = pixels[offset + 1] = pixels[offset + 2] = (byte)(Math.Clamp(level, 0, 255) * aperture);
                pixels[offset + 3] = 255;
            }
        });

        var layout = (canvas with { Fit = OutputFit.Fit }).Geometry(Width, Height);
        return new(OutputComposer.Compose(new(Width, Height, pixels), layout), []);
    }
}
