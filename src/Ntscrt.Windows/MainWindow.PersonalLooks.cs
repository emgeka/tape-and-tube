// SPDX-License-Identifier: GPL-3.0-only
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Ntscrt.Windows;

public partial class MainWindow
{
    private readonly string _personalLookFolder;

    private void RefreshPersonalLooks()
    {
        try
        {
            var looks = PersonalLookLibrary.Read(_personalLookFolder, _shaders.Keys);
            PersonalLooks.Children.Clear();
            foreach (var look in looks)
            {
                var export = new Button { Content = "JSON", Margin = new Thickness(4, 0, 0, 0) };
                export.SetResourceReference(ToolTipProperty, "PersonalLookExportLabel");
                export.SetResourceReference(AutomationProperties.NameProperty, "PersonalLookExportLabel");
                export.Click += (_, _) => ExportPersonalLook(look);
                DockPanel.SetDock(export, Dock.Right);
                var apply = new Button
                {
                    Content = new TextBlock { Text = look.Name, TextWrapping = TextWrapping.Wrap },
                    Tag = look, HorizontalContentAlignment = HorizontalAlignment.Stretch, Margin = new Thickness(0)
                };
                AutomationProperties.SetName(apply, look.Name);
                apply.Click += (_, _) => ApplyPersonalLook(look);
                PersonalLooks.Children.Add(new DockPanel { Margin = new Thickness(0, 0, 0, 8), Children = { export, apply } });
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            if (_ready) Error(ex);
            else Trace.TraceWarning("Personal looks folder could not be read: {0}", ex.Message);
        }
    }

    private void ApplyPersonalLook(LookPreset look)
    {
        if (!CanApplyBasicLook) return;
        try
        {
            ApplyLookPreset(look, preserveGeometry: true, keepPlayback: _playing && _video != null);
            Status.Text = Localization.T("Preset geladen.");
        }
        catch (Exception ex) { Error(ex); }
    }

    private void SavePersonalLook(object sender, RoutedEventArgs e)
    {
        if (!_ready || _importedLook != null || _exportCancellation != null) return;
        var name = AskPersonalLookName();
        if (name == null) return;
        try
        {
            StorePersonalLook(CaptureLook(includeGeometry: false) with { Name = name });
        }
        catch (Exception ex) { Error(ex); }
    }

    private void ImportPersonalLook(object sender, RoutedEventArgs e)
    {
        if (!_ready || _exportCancellation != null) return;
        var dialog = new OpenFileDialog { Title = Localization.T("Look importieren…"), Filter = "JSON|*.json" };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var look = ReadPersonalLookImport(dialog.FileName);
            var name = AskPersonalLookName(look.Name ?? "");
            if (name != null) StorePersonalLook(look with { Name = name });
        }
        catch (Exception ex) { Error(ex); }
    }

    private LookPreset ReadPersonalLookImport(string path)
    {
        if (new FileInfo(path).Length > LookPreset.MaxFileBytes)
            throw new InvalidDataException(Localization.T("Preset ist zu groß."));
        var look = LookPreset.Parse(File.ReadAllText(path), _shaders.Keys);
        NtscProcessor.Process(PixelFrame.TestPattern(), look.Ntsc.ToJsonString(), 0);
        var name = PersonalLookLibrary.NormalizeName(look.Name)
            ?? PersonalLookLibrary.NormalizeName(Path.GetFileNameWithoutExtension(path));
        return look with { Kind = "tape-and-tube", Name = name, Crop = null, Output = null };
    }

    private void StorePersonalLook(LookPreset look)
    {
        var name = look.Name!;
        var replace = PersonalLookLibrary.Exists(_personalLookFolder, name);
        if (replace && MessageBox.Show(this, Localization.F($"Den eigenen Look „{name}“ ersetzen?"),
            Localization.T("Meine Looks"), MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
            return;
        PersonalLookLibrary.Save(_personalLookFolder, look, replace);
        RefreshPersonalLooks();
        Status.Text = Localization.T("Unter „Meine Looks“ gespeichert.");
    }

    private string? AskPersonalLookName(string suggestedName = "")
    {
        var field = new TextBox { Text = suggestedName, MaxLength = PersonalLookLibrary.MaxNameLength, Margin = new Thickness(0, 6, 0, 14) };
        AutomationProperties.SetName(field, Localization.T("Lookname"));
        var save = new Button { Content = Localization.T("Speichern"), IsDefault = true, IsEnabled = PersonalLookLibrary.NormalizeName(suggestedName) != null };
        var cancel = new Button { Content = Localization.T("Abbrechen"), IsCancel = true };
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Children = { cancel, save } };
        var panel = new StackPanel { Margin = new Thickness(18), Children =
            { new TextBlock { Text = Localization.T("Lookname") }, field, buttons } };
        var dialog = new Window
        {
            Title = Localization.T("Als eigenen Look speichern…"), Owner = this, Width = 380, ResizeMode = ResizeMode.NoResize,
            SizeToContent = SizeToContent.Height, WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Background = Background, Foreground = Foreground, ShowInTaskbar = false, Content = panel
        };
        field.TextChanged += (_, _) => save.IsEnabled = PersonalLookLibrary.NormalizeName(field.Text) != null;
        dialog.Loaded += (_, _) => { field.Focus(); field.SelectAll(); };
        save.Click += (_, _) => dialog.DialogResult = true;
        return dialog.ShowDialog() == true ? PersonalLookLibrary.NormalizeName(field.Text) : null;
    }

    private void ExportPersonalLook(LookPreset look)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var safeName = string.Concat(look.Name!.Select(c => invalidChars.Contains(c) ? '_' : c)).TrimEnd('.', ' ');
        var dialog = new SaveFileDialog
        {
            Title = Localization.T("Look als JSON exportieren…"), Filter = "JSON|*.json", DefaultExt = ".json",
            FileName = safeName.Length == 0 ? "look.json" : "look-" + safeName + ".json", OverwritePrompt = true
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            File.WriteAllText(dialog.FileName, look.ToJson());
            Status.Text = Localization.T("Preset gespeichert.");
        }
        catch (Exception ex) { Error(ex); }
    }
}
