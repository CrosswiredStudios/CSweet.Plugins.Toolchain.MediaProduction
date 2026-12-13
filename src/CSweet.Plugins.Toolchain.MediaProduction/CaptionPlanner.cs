using System.Text.Json;
using CSweet.Agent.SDK;

namespace CSweet.Plugins.Toolchain.MediaProduction;

public sealed class CaptionPlanner : CSweetAgentBase
{
    public const string Capability="creator.media.captions.v1";
    public override string AgentId => "com.csweet.toolchain.media-production";
    public override string Version => "0.1.0";
    private sealed record Input(string[] Captions,int SecondsPerShot);
    private sealed record Cue(int Start,int End,string Text);

    protected override Task<AgentWorkResult> ExecuteCapabilityCoreAsync(AgentCapabilityRequest request,
        AgentRuntimeContext context,CancellationToken token) => Task.FromResult(Plan(request));

    private static AgentWorkResult Plan(AgentCapabilityRequest request)
    {
        if (request.Capability != Capability) return AgentWorkResult.Failure("Unknown capability.");
        Input? input;
        try { input=request.Arguments.Deserialize<Input>(JsonSerializerOptions.Web); }
        catch (JsonException) { return AgentWorkResult.Failure("Invalid caption request."); }
        if (input is not { Captions.Length:>=1 and <=12, SecondsPerShot:>=1 and <=10 })
            return AgentWorkResult.Failure("Supply one to twelve captions and a shot duration of one to ten seconds.");
        var cues=new List<Cue>();
        foreach (var caption in input.Captions)
        {
            if (string.IsNullOrWhiteSpace(caption) || caption.Length>49 || caption.Any(char.IsControl))
                return AgentWorkResult.Failure("Use short single-line captions.");
            var words=caption.Split(' ',StringSplitOptions.RemoveEmptyEntries);
            var line=string.Join(' ',words);
            if (line.Length>24)
            {
                var split=Enumerable.Range(1,words.Length-1)
                    .Select(i=>(First:string.Join(' ',words[..i]),Second:string.Join(' ',words[i..])))
                    .Where(x=>x.First.Length<=24 && x.Second.Length<=24)
                    .OrderBy(x=>Math.Abs(x.First.Length-x.Second.Length)).FirstOrDefault();
                if (split.First == null) return AgentWorkResult.Failure("Shorten the caption to two lines of 24 characters.");
                line=split.First+"\n"+split.Second;
            }
            int start=cues.Count*input.SecondsPerShot;
            cues.Add(new(start,start+input.SecondsPerShot,line));
        }
        return AgentWorkResult.Success(new { cues });
    }
}
