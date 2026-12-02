// SPDX-License-Identifier: GPL-3.0-only
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Ntscrt.Windows;

public partial class MainWindow
{
    private enum OutputSizeMode { Preview, Source, Preset, Custom }
    private sealed record OutputSizeOption(OutputSizeMode Mode, string Label, OutputSettings? Size = null);
    private static readonly (string Label, int Width, int Height)[] OutputPresets =
        [("720p", 1280, 720), ("1080p", 1920, 1080), ("4K", 3840, 2160)];
    private bool? _portraitOutputChoices;
    private OutputSizeMode SelectedOutputMode => (OutputChoice.SelectedItem as OutputSizeOption)?.Mode ?? OutputSizeMode.Preview;
    private bool CanSnapOutputToScanlines => !HistoricalDisplayActive && SelectedOutputMode != OutputSizeMode.Source;
    private bool SnapOutputToScanlines => CanSnapOutputToScanlines && SnapScanlinesChoice.IsChecked == true;
    private OutputSettings? _outputSettings;
    private bool ComparisonExportActive => ComparisonExportChoice?.IsChecked == true;

    private void ComparisonExportChanged(object sender, RoutedEventArgs e)
    {
        if (_ready) UpdateOutputInfo();
    }

    private void ShowOutputOptions(object sender, RoutedEventArgs e)
    {
        OutputTab.IsSelected = true;
        OutputChoice.Focus();
    }
    private bool _syncOutputUi, _outputInputValid = true;

    private void RefreshOutputChoices(bool languageChanged = false)
    {
        var portrait = _source is { } source && source.Height > source.Width;
        if (_portraitOutputChoices == portrait && !languageChanged) return;
        _portraitOutputChoices = portrait;
        var previous = OutputChoice.SelectedItem as OutputSizeOption;
        var options = new List<OutputSizeOption>
        {
            new(OutputSizeMode.Preview, Localization.T("Wie Vorschau")),
            new(OutputSizeMode.Source, Localization.T("Wie Quelle"))
        };
        foreach (var usePortrait in new[] { portrait, !portrait })
        {
            foreach (var (label, width, height) in OutputPresets)
            {
                var size = usePortrait ? new OutputSettings(height, width) : new OutputSettings(width, height);
                options.Add(new(OutputSizeMode.Preset, $"{label} · {size.Width} × {size.Height}", size));
            }
        }
        options.Add(new(OutputSizeMode.Custom, Localization.T("Eigene Maße")));
        _syncOutputUi = true;
        OutputChoice.ItemsSource = options;
        OutputChoice.SelectedItem = options.FirstOrDefault(option => option.Mode == previous?.Mode && option.Size == previous?.Size)
            ?? options[0];
        _syncOutputUi = false;
    }

    private void RefreshOutputForSource()
    {
        RefreshOutputChoices();
        if (SelectedOutputMode == OutputSizeMode.Source) ReadOutputChoice();
        UpdateOutputInfo();
    }


    private void OutputChoiceChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_ready || _syncOutputUi) return;
        CustomOutputFields.Visibility = SelectedOutputMode == OutputSizeMode.Custom ? Visibility.Visible : Visibility.Collapsed;
        RefreshEffectAvailability();
        ApplyOutputChoice();
    }
    private void CustomOutputChanged(object sender, TextChangedEventArgs e)
    {
        if (_ready && !_syncOutputUi && SelectedOutputMode == OutputSizeMode.Custom) ApplyOutputChoice();
    }
    private void OutputFitChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_ready && !_syncOutputUi) ApplyOutputChoice();
    }

    private void SnapScanlinesChanged(object sender, RoutedEventArgs e)
    {
        if (!_ready) return;
        ExportButton.IsEnabled = false;
        Schedule();
    }

    private void ApplyOutputChoice()
    {
        ReadOutputChoice();
        UpdateOutputInfo();
        RefreshVideoExportButton();
        if (_outputInputValid) Schedule();
        else ExportButton.IsEnabled = false;
    }

    private void ReadOutputChoice()
    {
        try
        {
            OutputSettings? next = OutputChoice.SelectedItem switch
            {
                OutputSizeOption { Mode: OutputSizeMode.Source } when _source is { } source => new(source.Width, source.Height),
                OutputSizeOption { Mode: OutputSizeMode.Preset, Size: var preset } => preset,
                OutputSizeOption { Mode: OutputSizeMode.Custom } => new(
                    int.Parse(OutputWidth.Text, NumberStyles.None, CultureInfo.InvariantCulture),
                    int.Parse(OutputHeight.Text, NumberStyles.None, CultureInfo.InvariantCulture)),
                _ => null
            };
            if (next != null)
            {
                next = next with { Fit = OutputFitChoice.SelectedIndex == 1 ? OutputFit.Crop : OutputFit.Fit };
                next.Validate();
            }
            _outputSettings = next; _outputInputValid = true;
        }
        catch (Exception ex) when (ex is FormatException or OverflowException or ArgumentException)
        {
            _outputInputValid = false;
            if (SelectedOutputMode == OutputSizeMode.Source) _outputSettings = null;
        }
    }
    private void UpdateOutputInfo()
    {
        if (!_playing) UpdateGifEstimate();
        if (!_outputInputValid)
        {
            OutputSizeInfo.Text = Localization.T("Bitte gültige ganze Maße eingeben: 1–8192 Pixel, zusammen höchstens 24 Megapixel.");
            return;
        }
        int width, height;
        if (SnapOutputToScanlines && _output != null) { width = _output.Width; height = _output.Height; }
        else if (_outputSettings != null) { width = _outputSettings.Width; height = _outputSettings.Height; }
        else if (_output != null) { width = _output.Width; height = _output.Height; }
        else
        {
            OutputSizeInfo.Text = Localization.T(SelectedOutputMode == OutputSizeMode.Source ? "Wie Quelle" : "Bild und Video: Größe der Vorschau");
            return;
        }
        var comparison = ComparisonExportActive ? VideoExporter.ComparisonOutput(width, height, _outputSettings) : null;
        var mp4Width = VideoExporter.Mp4Dimension(comparison?.Width ?? width);
        var mp4Height = VideoExporter.Mp4Dimension(comparison?.Height ?? height);
        OutputSizeInfo.Text = comparison == null
            ? Localization.F($"Bild: {width} × {height} · MP4, MOV, WebM: {mp4Width} × {mp4Height}")
            : Localization.F($"Bild: {width} × {height} · Vergleichsvideo: {mp4Width} × {mp4Height}");
    }

    private void GifOptionsChanged(object sender, TextChangedEventArgs e)
    {
        if (_ready) UpdateGifEstimate();
    }

    private void UpdateGifEstimate()
    {
        GifWarningText.Visibility = Visibility.Collapsed;
        if (!_outputInputValid || TimelineInfo is not { } info)
        {
            GifEstimateText.Visibility = Visibility.Collapsed;
            return;
        }

        GifEstimateText.Visibility = Visibility.Visible;
        if (!TryGetGifSettings(out var options))
        {
            GifEstimateText.Text = Localization.T("GIF-Breite: 64–1920 px. GIF-Bildrate: 1–50 Bilder/s.");
            return;
        }

        var crop = _importedLook != null ? _importedLook.Crop : _sourceCrop;
        try
        {
            var comparison = ComparisonExportActive ? VideoExporter.ComparisonOutput(
                _output?.Width ?? info.Width, _output?.Height ?? info.Height, _outputSettings, gif: true, gifWidth: options.Width) : null;
            var estimate = comparison == null
                ? VideoExporter.EstimateGif(info, _outputSettings, crop, options,
                    SnapOutputToScanlines, _previewScanlineRows)
                : new GifEstimate(comparison.Width, comparison.Height, new VideoExporter.GifTiming(info, options.Fps).Count);
            var unit = estimate.Megabytes < 1 ? "kB" : "MB";
            var size = estimate.Megabytes < 1 ? estimate.Megabytes * 1000 : estimate.Megabytes;
            GifEstimateText.Text = Localization.F($"Geschätzt {size:0.##} {unit} · {estimate.Width} × {estimate.Height}");
            GifWarningText.Visibility = estimate.IsLarge ? Visibility.Visible : Visibility.Collapsed;
        }
        catch (OverflowException)
        {
            GifEstimateText.Visibility = Visibility.Collapsed;
            GifWarningText.Visibility = Visibility.Visible;
        }
    }

    private void RestoreOutput(OutputSettings? settings)
    {
        _syncOutputUi = true;
        _outputSettings = settings; _outputInputValid = true;
        var options = OutputChoice.Items.OfType<OutputSizeOption>();
        OutputChoice.SelectedItem = settings == null ? options.First(option => option.Mode == OutputSizeMode.Preview)
            : options.FirstOrDefault(option => option.Size is { } size && size.Width == settings.Width && size.Height == settings.Height)
                ?? options.First(option => option.Mode == OutputSizeMode.Custom);
        if (settings != null)
        {
            OutputWidth.Text = settings.Width.ToString(CultureInfo.InvariantCulture);
            OutputHeight.Text = settings.Height.ToString(CultureInfo.InvariantCulture);
            OutputFitChoice.SelectedIndex = settings.Fit == OutputFit.Crop ? 1 : 0;
        }
        CustomOutputFields.Visibility = SelectedOutputMode == OutputSizeMode.Custom ? Visibility.Visible : Visibility.Collapsed;
        _syncOutputUi = false;
        RefreshEffectAvailability();
        UpdateOutputInfo();
    }
}
