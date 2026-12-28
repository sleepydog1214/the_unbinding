namespace TheUnbinding.Core;

/// <summary>
/// What the captain has done so far in Chapter 1. The Sky-Port scene root owns one instance,
/// each director records its own beats, and later scenes read them for flavour.
/// Nothing here may block progress.
/// </summary>
public sealed class Chapter1State
{
    public Chapter1StoryRules.Scene1Choice? Scene1Choice { get; set; }
    public Chapter1StoryRules.Scene4Choice? Scene4Choice { get; set; }

    /// <summary>How the captain crossed to Berth Nine: the trolley or the drawbridge.</summary>
    public string BerthRoute { get; set; } = VerifyOptions.DefaultRoute;

    public bool LogbookRead { get; set; }
    public bool ChartRoomInspected { get; set; }
    public bool BeaconRead { get; set; }
    public bool BeaconLocked { get; set; }

    public bool IsCuriousExplorer => Scene1Choice == Chapter1StoryRules.Scene1Choice.CuriousExplorer;
    public bool IsDirectPragmatic => Scene1Choice == Chapter1StoryRules.Scene1Choice.DirectPragmatic;
}
