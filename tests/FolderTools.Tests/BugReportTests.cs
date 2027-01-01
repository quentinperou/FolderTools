using FolderTools.Core;

namespace FolderTools.Tests;

public class BugReportTests
{
    [Fact]
    public void TitleAndBody_ComeBackWholeFromTheAddress()
    {
        const string title = "Problème : 100 % & plus";
        const string body = "### Que s'est-il passé ?\n\n````text\nFolderTools 1.5.0 #1 a+b\n````\n";

        var uri = new Uri(BugReport.NewIssueUrl("me/app", title, body));

        Assert.Equal("https://github.com/me/app/issues/new", uri.GetLeftPart(UriPartial.Path));
        var query = uri.Query.TrimStart('?').Split('&').Select(p => p.Split('=', 2)).ToDictionary(p => p[0], p => Uri.UnescapeDataString(p[1]));
        Assert.Equal("bug", query["labels"]);
        Assert.Equal(title, query["title"]);
        Assert.Equal(body, query["body"]);
    }
}
