// SPDX-License-Identifier: GPL-3.0-only
using System.Windows;

namespace Ntscrt.Windows;

public partial class MainWindow
{
    private PalSettings? ReadPalSettings() => PalEnabled.IsChecked == true
        ? new(PalPhaseChoice.SelectedIndex, PalDelayLineChoice.IsChecked == true, (int)PalNoiseChoice.Value)
        : null;

    private void RestorePal(PalSettings? settings)
    {
        PalEnabled.IsChecked = settings != null;
        var values = settings ?? new PalSettings();
        PalPhaseChoice.SelectedIndex = values.PhaseError;
        PalDelayLineChoice.IsChecked = values.DelayLine;
        PalNoiseChoice.Value = values.Noise;
    }

    private void SignalStandardChecked(object sender, RoutedEventArgs e)
    {
        if (!_ready) return;
        if (ReferenceEquals(sender, PalEnabled)) NtscEnabled.IsChecked = false;
        else PalEnabled.IsChecked = false;
        Changed(sender, e);
    }
}
