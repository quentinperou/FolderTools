using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Media;
using FolderTools.Core;

namespace FolderTools;

/// <summary>
/// "Report a problem" (Settings → About, like ScreenClip's): shows the technical details the GitHub issue will hold,
/// then opens it in the browser, where the user says what happened and sends it, or not.
/// </summary>
public partial class ReportWindow : Window
{
    private readonly string _details;

    public ReportWindow(Window owner)
    {
        Owner = owner;
        InitializeComponent();
        _details = Details(AppSettings.Load(), VisualTreeHelper.GetDpi(owner).DpiScaleX);
        DetailsBox.Text = _details.Replace("\n", Environment.NewLine);
    }

    // In English whatever the language of the app: the author reads them. No path and no name: the lists of ignored
    // files and folders, which the user types, are only given as default or changed.
    private static string Details(AppSettings s, double scale)
    {
        static string OnOff(bool on) => on ? "on" : "off";
        static string Changed(IEnumerable<string> list, IEnumerable<string> byDefault) => list.SequenceEqual(byDefault) ? "default" : "changed";

        bool installed = File.Exists(Path.Combine(AppContext.BaseDirectory, "unins000.exe"));
        var text = new StringBuilder();
        text.Append($"FolderTools {Updater.CurrentVersion}, {(installed ? "installed" : "not installed (run from another folder)")}{(WindowsShell.IsElevated ? ", as administrator" : "")}\n");
        text.Append($"Updates: {s.UpdateChannel}, check at startup {OnOff(s.CheckForUpdatesAtStartup)}\n");
        text.Append($"Windows {Environment.OSVersion.Version} {RuntimeInformation.OSArchitecture}, .NET {Environment.Version}, display at {scale * 100:0} %\n");
        text.Append($"Language: {s.Language} (shown {CultureInfo.CurrentUICulture.Name}, formats {CultureInfo.CurrentCulture.Name}), theme: {s.Theme}\n");
        text.Append($"Context menu {OnOff(AppSettings.ShowInNewContextMenu)}: sizes {OnOff(AppSettings.ShowSizeEntry)}, empty folders {OnOff(AppSettings.ShowCleanEntry)}, "
            + $"photos {OnOff(AppSettings.ShowPhotosEntry)}, flatten {OnOff(AppSettings.ShowFlattenEntry)}, duplicates {OnOff(AppSettings.ShowDuplicatesEntry)}, "
            + $"colors {OnOff(AppSettings.ShowColorEntry)}\n");
        text.Append($"Empty folders: {(s.DeleteToRecycleBin ? "recycle bin" : "deleted for good")}, ignored files {Changed(s.IgnoredFiles, AppSettings.DefaultIgnoredFiles)}, "
            + $"ignored folders {Changed(s.IgnoredFolders, AppSettings.DefaultIgnoredFolders)}\n");
        text.Append($"Photos: {s.PhotoLayout}, undated {s.PhotoUndated}. Flatten: {s.FlattenDepth}, {s.FlattenNaming}. Duplicates: keep {s.DuplicateKeep}");
        return text.ToString();
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        string body = $"### {Strings.Get("ReportWhatHappened")}\n\n<!-- {Strings.Get("ReportWhatHappenedHint")} -->\n\n\n\n"
            + $"### {Strings.Get("ReportTechnical")}\n\n```text\n{_details}\n```\n";
        string url = BugReport.NewIssueUrl(UpdateFeed.Repository, Strings.Get("ReportIssueTitle"), body);
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        Close();
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            Clipboard.SetText(DetailsBox.Text);
            Status.Visibility = Visibility.Visible;
        }
        catch (ExternalException)
        {
            // The clipboard is held by another app: the text stays there to be selected.
        }
    }
}
