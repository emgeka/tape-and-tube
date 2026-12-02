// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;
using System.Windows.Controls;

namespace Ntscrt.Windows;

public partial class MainWindow
{
    private const int SoundFollowLook = 0, SoundTelevision = 1, SoundVhs = 2, SoundWeakReception = 3, SoundCustom = 4, SoundSilent = 5;
    private bool _restoringSound;

    private SoundSettings? SoundForLook()
    {
        if (_importedLook is { } imported) return imported.Crt ? SoundSettings.Television : null;
        if (SelectedFilm == FilmCapture.Kinetoscope) return SoundSettings.Silent;
        if (SelectedFilm == FilmCapture.Kinescope) return SoundSettings.FilmPrint;
        if (VcrEnabled.IsChecked == true || NtscEnabled.IsChecked == true) return SoundSettings.Vhs;
        if (PalEnabled.IsChecked == true && ReceptionEnabled.IsChecked == true) return SoundSettings.WeakReception;
        if (SelectedHistoricalDisplay == HistoricalDisplay.Baird30) return SoundSettings.EarlyTelevision;
        if (PalEnabled.IsChecked == true || CrtEnabled.IsChecked == true ||
            SelectedHistoricalDisplay == HistoricalDisplay.British405)
            return SoundSettings.Television;
        return null;
    }

    private SoundSettings? SelectedSound(int selection) => selection switch
    {
        SoundFollowLook => SoundForLook(),
        SoundTelevision => SoundSettings.Television,
        SoundVhs => SoundSettings.Vhs,
        SoundWeakReception => SoundSettings.WeakReception,
        SoundSilent => SoundSettings.Silent,
        SoundCustom => new(SoundMonoChoice.IsChecked == true, (int)SoundLowCutChoice.Value,
            (int)SoundHighCutChoice.Value, (int)SoundCompressionChoice.Value),
        _ => null
    };

    private SoundSettings? ActiveSound() =>
        SoundProcessingChoice.IsChecked == true ? SelectedSound(SoundProfileChoice.SelectedIndex) : null;

    private void SetSoundControls(SoundSettings settings)
    {
        SoundMonoChoice.IsChecked = settings.Mono;
        SoundLowCutChoice.Value = settings.LowCutHz;
        SoundHighCutChoice.Value = settings.HighCutHz;
        SoundCompressionChoice.Value = settings.CompressionRatio;
    }

    private void RestoreSound(SoundSettings? settings)
    {
        _restoringSound = true;
        SoundProfileChoice.SelectedIndex = settings switch
        {
            null => SoundFollowLook,
            { Muted: true } => SoundSilent,
            _ => SoundCustom
        };
        SetSoundControls(settings ?? SoundSettings.Television);
        SoundCustomControls.Visibility = SoundProfileChoice.SelectedIndex == SoundCustom ? Visibility.Visible : Visibility.Collapsed;
        _restoringSound = false;
    }

    private void SoundProfileChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_ready || _restoringSound) return;
        var custom = SoundProfileChoice.SelectedIndex == SoundCustom;
        if (custom && e.RemovedItems.Count > 0)
        {
            _restoringSound = true;
            var previous = SelectedSound(SoundProfileChoice.Items.IndexOf(e.RemovedItems[0]));
            SetSoundControls(previous is { Muted: false } ? previous : SoundSettings.Television);
            _restoringSound = false;
        }
        SoundCustomControls.Visibility = custom ? Visibility.Visible : Visibility.Collapsed;
        SoundConfigurationChanged(sender, e);
    }

    private void SoundConfigurationChanged(object sender, RoutedEventArgs e)
    {
        if (_ready && !_restoringSound && PreviewAudioChoice.IsChecked == true)
            RefreshPlaybackAudio();
    }
}
