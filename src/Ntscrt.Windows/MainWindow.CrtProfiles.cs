// SPDX-License-Identifier: GPL-3.0-only
using System.Windows.Controls;

namespace Ntscrt.Windows;

public partial class MainWindow
{
    private bool _syncingCrtProfile;

    private void InitializeCrtProfiles()
    {
        foreach (var profile in CrtDisplayProfile.Profiles.Where(profile => _shaders.ContainsKey(profile.Shader)))
        {
            var item = new ComboBoxItem { Tag = profile };
            item.SetResourceReference(ContentControl.ContentProperty, profile.TitleResource);
            item.SetResourceReference(ToolTipProperty, profile.DescriptionResource);
            CrtProfileChoice.Items.Add(item);
        }
        SyncCrtProfile();
    }

    private void CrtProfileChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_ready || _syncingCrtProfile || CrtProfileChoice.SelectedItem is not ComboBoxItem { Tag: CrtDisplayProfile profile }) return;
        _syncingCrtProfile = true;
        try
        {
            ShaderChoice.SelectedItem = profile.Shader;
            _shaderValues.Clear();
            foreach (var (name, value) in profile.Parameters) _shaderValues.Add(name, value);
            ResetShaderControls();
        }
        finally { _syncingCrtProfile = false; }
        RefreshKeyframeAvailability();
        Schedule();
    }

    private void SyncCrtProfile()
    {
        var shader = ShaderChoice.SelectedItem as string;
        var item = CrtProfileChoice.Items.OfType<ComboBoxItem>().FirstOrDefault(candidate =>
            candidate.Tag is CrtDisplayProfile profile && profile.Matches(shader, _shaderValues));
        _syncingCrtProfile = true;
        try { CrtProfileChoice.SelectedItem = item ?? CrtProfileChoice.Items[0]; }
        finally { _syncingCrtProfile = false; }
    }

    private void ResetShaderControls()
    {
        _controlsShader = null;
        CrtControls.Children.Clear();
        _keyframeShaderParameters = [];
    }
}
