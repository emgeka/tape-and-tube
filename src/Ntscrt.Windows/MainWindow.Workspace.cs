// SPDX-License-Identifier: GPL-3.0-only
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Data;

namespace Ntscrt.Windows;

public partial class MainWindow
{
    private static string WorkspaceModePath => Path.Combine(Path.GetDirectoryName(Localization.PreferencesPath)!, "workspace-mode.txt");
    private bool _workspaceModeChanged;
    private bool CanApplyBasicLook => _ready && (_importedLook == null || _basicOriginalActive) && _exportCancellation == null;

    private void InitializeWorkspace()
    {
        foreach (var (heading, looks) in BasicLookCatalog.Groups)
        {
            var label = new TextBlock { Style = (Style)FindResource("SectionLabel"), TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, BasicLooks.Children.Count == 0 ? 0 : 12, 0, 8) };
            label.SetResourceReference(TextBlock.TextProperty, heading);
            AutomationProperties.SetHeadingLevel(label, AutomationHeadingLevel.Level2);
            BasicLooks.Children.Add(label);
            foreach (var look in looks) AddBasicLook(look);
        }
        AddPackagedOriginalLooks();
        RefreshPersonalLooks();
        WorkspaceModeSwitch.IsChecked = ReadExpertMode(WorkspaceModePath);
        ApplyWorkspaceMode();
    }

    private void AddPackagedOriginalLooks()
    {
        if (!Directory.Exists(PresetDialogs.NtscrtFolder)) return;
        var featured = BasicLookCatalog.Groups.SelectMany(group => group.Looks)
            .Select(look => look.OriginalName).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var path in Directory.EnumerateFiles(PresetDialogs.NtscrtFolder, "*.json").OrderBy(Path.GetFileName))
        {
            var name = Path.GetFileNameWithoutExtension(path);
            if (featured.Contains(name)) continue;
            var button = new Button { Content = new TextBlock { Text = name, TextWrapping = TextWrapping.Wrap },
                HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0, 4, 0, 0) };
            button.Click += (_, _) => ApplyLibraryLook(() => File.ReadAllText(path), name);
            OriginalLooks.Children.Add(button);
        }
        OriginalLooksSection.Visibility = OriginalLooks.Children.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    private void AddBasicLook(BasicLook look)
    {
        var title = new TextBlock { FontWeight = FontWeights.SemiBold, FontSize = 15, TextWrapping = TextWrapping.Wrap };
        if (look.TitleResource is { } titleResource) title.SetResourceReference(TextBlock.TextProperty, titleResource);
        else if (look.OriginalName is { } original) title.Text = original;
        else if (look.DigitalFormat is { } format)
            Localization.BindEffectText(title, TextBlock.TextProperty, DigitalCatalog.Find(format).Name);
        var description = new TextBlock { TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 0) };
        description.SetResourceReference(TextBlock.TextProperty, look.DescriptionResource);
        description.SetResourceReference(TextBlock.ForegroundProperty, "Muted");
        var origin = new TextBlock { FontSize = 11, Margin = new Thickness(0, 6, 0, 0), TextWrapping = TextWrapping.Wrap };
        origin.SetResourceReference(TextBlock.TextProperty, look.OriginalName != null ? "BasicNtscrtOrigin" : "BasicTapeTubeOrigin");
        if (look.Pal != null) origin.Text = "Tape & Tube · PAL-CRT";
        origin.SetResourceReference(TextBlock.ForegroundProperty, look.OriginalName != null ? "Accent" : "Muted");
        var content = new StackPanel { Children = { title, description, origin } };
        var button = new Button { Content = content, Tag = look.Id, HorizontalContentAlignment = HorizontalAlignment.Stretch,
            Margin = new Thickness(0, 0, 0, 8), Padding = new Thickness(14, 11, 14, 11) };
        if (look.TitleResource != null && look.OriginalName != null) button.ToolTip = look.OriginalName;
        if (look.AnalogEffect != BasicAnalogEffect.None)
            button.ToolTip = look.Pal != null ? "PAL-CRT · NTSCRT · RetroArch" : "NTSCRT · ntsc-rs · RetroArch";
        if (look.CrtProfile is { } profile)
        {
            button.IsEnabled = _shaders.ContainsKey(profile.Shader);
            if (button.IsEnabled) button.ToolTip = $"{profile.Shader} · RetroArch";
            else
            {
                button.SetResourceReference(ToolTipProperty, "CrtProfileUnavailable");
                ToolTipService.SetShowOnDisabled(button, true);
            }
        }
        button.SetBinding(AutomationProperties.NameProperty, new Binding(nameof(TextBlock.Text)) { Source = title });
        button.SetBinding(AutomationProperties.HelpTextProperty, new Binding(nameof(TextBlock.Text)) { Source = description });
        button.Click += (_, _) => ApplyBasicLook(look);
        BasicLooks.Children.Add(button);
    }

    private void ApplyBasicLook(BasicLook look)
    {
        if (!CanApplyBasicLook) return;
        if (look.OriginalName is { } name)
        {
            ApplyLibraryLook(() => BasicLook.ReadOriginal(name), name);
            return;
        }
        try
        {
            var shader = _shaders.ContainsKey("crt-easymode") ? "crt-easymode" : _shaders.Keys.First();
            ApplyLookPreset(look.CreatePreset(shader), preserveGeometry: true, keepPlayback: _playing && _video != null);
            Status.Text = Localization.T("Preset geladen.");
        }
        catch (Exception ex) { Error(ex); }
    }

    private void ApplyLibraryLook(Func<string> read, string name)
    {
        if (!CanApplyBasicLook) return;
        try
        {
            var original = read();
            var imported = NtscrtImportedLook.Parse(original)
                ?? throw new InvalidDataException(Localization.T("Unbekanntes oder ungültiges Presetformat."));
            ApplyImportedLook(imported with { Crop = _sourceCrop }, original, name + ".json",
                fromBasic: true, keepPlayback: _playing && _video != null);
            Status.Text = Localization.T("Preset geladen.");
        }
        catch (Exception ex) { Error(ex); }
    }

    private void WorkspaceModeChanged(object sender, RoutedEventArgs e)
    {
        if (!_ready) return;
        _workspaceModeChanged = true;
        ApplyWorkspaceMode();
    }

    private void ApplyWorkspaceMode()
    {
        var expert = WorkspaceModeSwitch.IsChecked == true;
        WorkspaceModeSwitch.SetResourceReference(ContentControl.ContentProperty, expert ? "WorkspaceExpertLabel" : "WorkspaceBasicLabel");
        if (expert) ExpertEffectsTab.Visibility = Visibility.Visible;
        if (WorkspaceTabs.SelectedItem != OutputTab)
            WorkspaceTabs.SelectedItem = expert ? ExpertEffectsTab : BasicTab;
        ExpertEffectsTab.Visibility = ExpertAnimationTab.Visibility = expert ? Visibility.Visible : Visibility.Collapsed;
    }

    internal static bool ReadExpertMode(string path)
    {
        try { return File.Exists(path) && File.ReadAllText(path).Trim() == "expert"; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { return false; }
    }

    internal static void WriteWorkspaceMode(string path, bool expert)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, expert ? "expert" : "basic");
            File.Move(temporary, path, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }

    private void SaveWorkspaceMode()
    {
        if (!_workspaceModeChanged) return;
        try { WriteWorkspaceMode(WorkspaceModePath, WorkspaceModeSwitch.IsChecked == true); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.TraceWarning("Workspace mode preference could not be saved: {0}", ex.Message);
        }
    }
}
