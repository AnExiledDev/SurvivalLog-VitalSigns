using ExiledToolkit.Web;
using VitalSigns.Core;
using Xunit;

namespace VitalSigns.Tests;

public class PageCallsTests
{
    [Fact]
    public void The_install_call_carries_the_whole_script_and_the_reading()
    {
        const string script = "(function(){window.__slvitals={apply:function(){return \"ok\";}};})();\n// last line";
        var call = PageCalls.Install(script, 3600, "{zh:false}");

        Assert.Contains(JsText.Literal(script), call);
        Assert.Contains("w.__slvitals.apply(3600,{zh:false})", call);
    }

    /// <summary>The clock goes every check; the reading only when the page does not already hold it.</summary>
    [Fact]
    public void A_check_carries_the_clock_and_the_reading_only_when_given_one()
    {
        Assert.Contains("w.__slvitals.apply(7200))", PageCalls.Check(7200, null));
        Assert.Contains("w.__slvitals.apply(7200,null))", PageCalls.Check(7200, PageData.NoPlayer));
    }

    /// <summary>The words land once the script is known to be there, and before the reading that shows them.</summary>
    [Fact]
    public void Words_go_after_the_script_is_found_and_before_the_reading()
    {
        const string words = "w.__slvitalsWords={};";
        var check = PageCalls.Check(7200, null, words);
        var install = PageCalls.Install("x", 7200, "{}", words);

        Assert.True(check.IndexOf("if(!w.__slvitals)") < check.IndexOf(words));
        Assert.True(check.IndexOf(words) < check.IndexOf("w.__slvitals.apply("));
        Assert.True(install.IndexOf("if(!w.__slvitals)") < install.IndexOf(words));
        Assert.True(install.IndexOf(words) < install.IndexOf("w.__slvitals.apply("));
    }
}
