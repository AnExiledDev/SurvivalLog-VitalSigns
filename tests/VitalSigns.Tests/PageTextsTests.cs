using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using VitalSigns.Core;
using Xunit;

namespace VitalSigns.Tests;

public class PageTextsTests
{
    private static string Script()
    {
        using var stream = typeof(PageTextsTests).Assembly.GetManifestResourceStream("VitalSigns.vitalsigns.js")!;
        using var reader = new StreamReader(stream);

        return reader.ReadToEnd();
    }

    [Fact]
    public void Every_word_the_script_reads_is_sent_and_every_word_sent_is_read()
    {
        var sent = PageTexts.Words.Named.Select(line => line.Name).ToHashSet();
        var read = Regex.Matches(Script(), @"(?:word|fill)\('([A-Za-z0-9]+)'").Select(match => match.Groups[1].Value).Distinct().ToArray();

        Assert.NotEmpty(read);
        Assert.All(read, name => Assert.Contains(name, sent));
        Assert.All(sent, name => Assert.Contains(name, read));
    }

    /// <summary>Every line a player reads lives in PageTexts, where a translation can reach it.</summary>
    [Fact]
    public void The_script_keeps_no_Chinese()
    {
        Assert.DoesNotMatch(@"[\u3000-\u9fff\uff00-\uffef]", Script());
    }

    [Fact]
    public void Each_language_sends_its_own_words()
    {
        Assert.Equal("Satiety", PageScript.On().Text("window.__slvitalsWords.stat0"));
        Assert.Equal("饱腹", PageScript.On(isChinese: true).Text("window.__slvitalsWords.stat0"));
    }
}
