using CSweet.Agent.SDK;
using CSweet.Agent.Testing;

namespace CSweet.Plugins.Toolchain.MediaProduction.Tests;

[Trait("Category","AgentHarness")]
public sealed class CapabilityTests
{
    private static Task<AgentWorkResult> Plan(string[] captions,int seconds=6) =>
        new AgentTestHost(new CaptionPlanner(),new AgentTestRuntime())
            .ExecuteCapabilityAsync(CaptionPlanner.Capability,new { captions,secondsPerShot=seconds });

    [Fact]
    public async Task Caption_track_preserves_words_boundaries_and_timing()
    {
        string[] captions=["What stays the same?", "Four equal sides. Four right angles."];
        var result=await Plan(captions);
        Assert.True(result.Succeeded,result.Error);
        var cues=result.Value!.Value.GetProperty("cues");
        Assert.Equal(2,cues.GetArrayLength());
        for(var i=0;i<2;i++)
        {
            var cue=cues[i];
            Assert.Equal(i*6,cue.GetProperty("start").GetInt32());
            Assert.Equal((i+1)*6,cue.GetProperty("end").GetInt32());
            var text=cue.GetProperty("text").GetString()!;
            Assert.Equal(captions[i],text.Replace('\n',' '));
            Assert.All(text.Split('\n'),line=>Assert.InRange(line.Length,1,24));
        }
    }

    [Theory]
    [InlineData("1234567890123456789012345",6)]
    [InlineData("One\nTwo",6)]
    [InlineData("Too long",11)]
    public async Task Invalid_track_yields_no_cues(string caption,int seconds)
    {
        var result=await Plan([caption],seconds);
        Assert.False(result.Succeeded);
        Assert.Null(result.Value);
    }
}
