# Media Production

Install this service in the producer's business and bind `creator.media.captions.v1`. The service returns timed caption cues, with balanced line breaks and no changes to the words. It accepts one to twelve single-line captions and a duration of one to ten seconds per shot. Each cue is limited to two lines of 24 characters.

A request such as `{"captions":["Turn it. Still a square?"],"secondsPerShot":6}` returns `{"cues":[{"start":0,"end":6,"text":"Turn it. Still a square?"}]}`. Times are seconds. A malformed caption fails the entire plan.

The producer validates both tracks and retains the returned cues before submitting media jobs. Generic FFmpeg encoding and file handling remain with the authorized C-Sweet media processor. This plug-in has no file, account, shell or network grants.

Run `dotnet test -c Release --filter Category=AgentHarness` and `dotnet pack src/CSweet.Plugins.Toolchain.MediaProduction -c Release`. The installable service artifact is a reviewed Linux x64 .cspb.
