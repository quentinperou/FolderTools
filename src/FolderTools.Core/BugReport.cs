namespace FolderTools.Core;

/// <summary>The address of a new GitHub issue, already filled in: the user completes it there and sends it, or not.</summary>
public static class BugReport
{
    public static string NewIssueUrl(string repository, string title, string body) =>
        $"https://github.com/{repository}/issues/new?labels=bug&title={Uri.EscapeDataString(title)}&body={Uri.EscapeDataString(body)}";
}
