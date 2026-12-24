using ExiledToolkit.Kit;
using VitalSigns.Core;
using VitalSigns.Core.Acts;
using Xunit;

namespace VitalSigns.Tests;

public class TranslationTests
{
    [Fact]
    public void Every_line_is_translated_in_every_language_the_mod_comes_in()
    {
        var problems = TranslationCheck.Problems(typeof(TranslationTests).Assembly, "VitalSigns", typeof(ActTexts), typeof(AlertTexts), typeof(PageTexts), typeof(PickerTexts));

        Assert.True(problems.Count == 0, string.Join("\n", problems));
    }
}
