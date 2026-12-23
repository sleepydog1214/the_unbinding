using TheUnbinding.Core;
using static TheUnbinding.Core.Chapter1StoryRules;

namespace TheUnbinding.Tests;

public class Chapter1StoryRulesTests
{
    [Theory]
    [InlineData(0, Scene1Choice.DashingSwashbuckler)]
    [InlineData(1, Scene1Choice.CuriousExplorer)]
    [InlineData(2, Scene1Choice.DirectPragmatic)]
    [InlineData(-4, Scene1Choice.DashingSwashbuckler)]
    [InlineData(9, Scene1Choice.DirectPragmatic)]
    public void Scene1_choice_clamps_to_the_three_voices(int index, Scene1Choice expected)
    {
        Assert.Equal(expected, ClampScene1Choice(index));
    }

    [Theory]
    [InlineData(Scene1Choice.DashingSwashbuckler)]
    [InlineData(Scene1Choice.CuriousExplorer)]
    [InlineData(Scene1Choice.DirectPragmatic)]
    public void Every_scene1_choice_opens_the_alley_gate(Scene1Choice choice)
    {
        Assert.True(Scene1OpensAlleyGate(choice));
        Assert.Contains("The alley gate opens toward the catwalks.", Scene1ResultLines(choice));
        Assert.Equal(3, Scene1ResultLines(choice).Length);
    }

    [Fact]
    public void Scene1_flavour_is_optional_and_never_the_only_path()
    {
        Assert.True(Scene1AddsJournal(Scene1Choice.CuriousExplorer));
        Assert.False(Scene1AddsJournal(Scene1Choice.DashingSwashbuckler));
        Assert.False(Scene1AddsJournal(Scene1Choice.DirectPragmatic));
        Assert.True(Scene1KicksDyeCask(Scene1Choice.DirectPragmatic));
        Assert.False(Scene1KicksDyeCask(Scene1Choice.CuriousExplorer));
        Assert.Equal("Journal: The Wayfarer key opens the derelict ship in Berth Nine.", CuriousJournalNote);
        Assert.Equal(3, Scene1ChoiceLabels.Length);
        Assert.All(Scene1ChoiceLabels, label => Assert.False(string.IsNullOrWhiteSpace(label)));
    }

    [Theory]
    [InlineData(Scene1Choice.CuriousExplorer, 0, "Captain")]
    [InlineData(Scene1Choice.CuriousExplorer, 1, "Captain Vane")]
    [InlineData(Scene1Choice.DashingSwashbuckler, 0, "Captain")]
    [InlineData(Scene1Choice.DashingSwashbuckler, 1, "Captain Vane")]
    [InlineData(Scene1Choice.DirectPragmatic, 0, "Cloud-Port Alley")]
    public void Scene1_result_speakers_follow_the_chosen_voice(Scene1Choice choice, int line, string speaker)
    {
        Assert.Equal(speaker, Scene1ResultSpeaker(choice, line));
    }

    [Theory]
    [InlineData(0, Scene4Choice.CuriousExplorer)]
    [InlineData(1, Scene4Choice.DashingSwashbuckler)]
    [InlineData(7, Scene4Choice.DashingSwashbuckler)]
    public void Scene4_offers_two_voices_that_both_continue(int index, Scene4Choice expected)
    {
        var choice = ClampScene4Choice(index);
        Assert.Equal(expected, choice);
        Assert.True(Scene4ChoiceContinues(choice));
        Assert.Equal(2, Scene4FlourishLines(choice).Length);
        Assert.Equal(2, Scene4ChoiceLabels.Length);
    }

    [Fact]
    public void Scene4_flourish_lines_match_the_two_voices()
    {
        Assert.Contains("smooth arc", Scene4FlourishLines(Scene4Choice.CuriousExplorer)[1]);
        Assert.Contains("barrel-rolls", Scene4FlourishLines(Scene4Choice.DashingSwashbuckler)[1]);
    }

    [Fact]
    public void First_scene3_hint_does_not_solve_a_lock()
    {
        Assert.False(FirstHintSolvesLock);
        Assert.False(HintNudgesLock(1));
        Assert.False(HintNudgesLock(2));
        Assert.True(HintNudgesLock(3));
        Assert.Contains("same symbol as the glowing ring", HintLevel1);
    }

    [Fact]
    public void Later_hints_name_the_lock_then_offer_a_gentle_turn()
    {
        var named = HintLevel2("The port winch", "Wave", "Star", "Port hull ring");
        Assert.Contains("The port winch", named);
        Assert.Contains("Star", named);
        Assert.Contains("Port hull ring", named);

        var nudge = HintNudge("The stern winch", "Wave");
        Assert.Contains("gentle turn", nudge);
        Assert.Contains("Wave", nudge);
    }

    [Theory]
    [InlineData("MooringLockA", "The port winch")]
    [InlineData("MooringLockB", "The starboard winch")]
    [InlineData("MooringLockC", "The stern winch")]
    public void Lock_titles_match_the_three_winches(string name, string title)
    {
        Assert.Equal(title, LockTitle(name));
    }

    [Fact]
    public void Logbook_and_boarding_flavour_follow_the_scene1_voice()
    {
        Assert.NotNull(LogbookJournal(true));
        Assert.Null(LogbookJournal(false));
        Assert.Contains("crewman still sleeps below", LogbookFeedback(true));
        Assert.Contains("named The Lantern", LogbookFeedback(false));
        Assert.True(BoardsPromptly(true));
        Assert.False(BoardsPromptly(false));
        Assert.Contains("Board promptly", UnlockFeedback(true));
        Assert.Contains("gangplank settles", UnlockFeedback(false));
        Assert.Contains("dormant crewman", BoardingCompleteFeedback(true, true));
        Assert.DoesNotContain("dormant crewman", BoardingCompleteFeedback(true, false));
        Assert.DoesNotContain("dormant crewman", BoardingCompleteFeedback(false, true));
    }

    [Fact]
    public void Scene5_chart_room_flavour_follows_curious_explorer()
    {
        Assert.Equal(3, ChartRoomLines(true).Length);
        Assert.Equal(2, ChartRoomLines(false).Length);
        Assert.Contains("Unbinding", ChartRoomJournal(true));
        Assert.Contains("Sunken Library", ChartRoomJournal(false));
    }

    [Theory]
    [InlineData(true, false, false, true)]
    [InlineData(false, true, false, true)]
    [InlineData(false, false, true, true)]
    [InlineData(false, false, false, false)]
    public void Beacon_locks_for_pragmatic_voice_a_second_read_or_verify_force(
        bool pragmatic,
        bool alreadyRead,
        bool verifyForce,
        bool expected)
    {
        Assert.Equal(expected, BeaconLocksOnUse(pragmatic, alreadyRead, verifyForce));
    }

    [Fact]
    public void Beacon_prompt_and_optional_flavour_never_block_the_ending()
    {
        Assert.Equal("Lock in the distress beacon", BeaconPrompt(true, false));
        Assert.Equal("Lock in the distress beacon", BeaconPrompt(false, true));
        Assert.Equal("Read the distress beacon", BeaconPrompt(false, false));
        Assert.False(OptionalFlavourBlocksEnding);
        Assert.True(Chapter2StartsFromBeacon);
        Assert.True(ShouldEnterChapter2AfterBeacon(true, false));
        Assert.False(ShouldEnterChapter2AfterBeacon(true, true));
        Assert.False(ShouldEnterChapter2AfterBeacon(false, false));
    }
}
