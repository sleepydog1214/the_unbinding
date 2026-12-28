using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 3 meeting with Vesper. Three voices, every choice continues, then the
/// bazaar encounter begins.
/// </summary>
public partial class Chapter3VesperDirector : SceneDirector
{
    private enum Phase
    {
        Waiting,
        Greeting,
        Choice,
        Result,
        Complete
    }

    private Phase _phase = Phase.Waiting;
    private string[] _lines = [];
    private int _lineIndex;
    private int _choiceHighlight;
    private Chapter3StoryRules.VesperChoice? _choice;
    private bool _verify;
    private float _verifyWait;
    private int _verifyChoice = 1;
    private bool _curiousFromArrival;

    public bool ChoseCuriousExplorer => _choice == Chapter3StoryRules.VesperChoice.CuriousExplorer;
    public bool ChoseDirectPragmatic => _choice == Chapter3StoryRules.VesperChoice.DirectPragmatic;
    public bool ChoseDashingSwashbuckler => _choice == Chapter3StoryRules.VesperChoice.DashingSwashbuckler;
    public Chapter3StoryRules.VesperChoice? Choice => _choice;

    protected override string LevelName => "TwilightBazaarLevel";

    public override void _Ready()
    {
        AddToGroup("chapter3_vesper");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        TickConfirm(dt);

        if (_phase is Phase.Waiting or Phase.Complete)
        {
            return;
        }

        if (_phase == Phase.Choice)
        {
            UpdateChoiceHighlight(ref _choiceHighlight, Chapter3StoryRules.VesperChoiceLabels.Length);
        }

        if (WantsConfirm(choosing: _phase == Phase.Choice))
        {
            HandleConfirm();
        }

        if (_verify)
        {
            UpdateVerify(dt);
        }
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (_phase == Phase.Choice && TryReadChoiceKey(@event, Chapter3StoryRules.VesperChoiceLabels.Length, out var index))
        {
            Choose(index);
            GetViewport().SetInputAsHandled();
        }
    }

    public void BeginMeeting(bool curiousFromArrival)
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        _curiousFromArrival = curiousFromArrival;
        _phase = Phase.Greeting;
        _lineIndex = 0;
        _lines = Chapter3StoryRules.VesperGreetingLines();
        Captain?.SetStoryLocked(true);
        ShowCurrentLine();
        ArmConfirm();
        GD.Print("The Unbinding: Vesper greets the captain in the Twilight Bazaar.");
        if (_verify)
        {
            _verifyWait = 0.3f;
        }
    }

    private void BindWorld()
    {
        BindCast();
        BindChoices(Choose);

        _verify = ChapterLaunch.IsChapter3VerifyRequested(OS.GetEnvironment);
        _verifyChoice = ChapterLaunch.ParseChapter3Choice(OS.GetEnvironment(ChapterLaunch.Chapter3ChoiceEnvVar));
        if (_verify)
        {
            GD.Print($"The Unbinding: Chapter 3 Vesper verify mode on, choice={_verifyChoice}.");
        }
    }

    private void ShowCurrentLine()
    {
        if (_lineIndex < 0 || _lineIndex >= _lines.Length)
        {
            return;
        }

        var speaker = _phase == Phase.Greeting
            ? (_lineIndex == 0 ? "Twilight Bazaar" : "Vesper")
            : _choice == null
                ? "Twilight Bazaar"
                : Chapter3StoryRules.VesperResultSpeaker(_choice.Value, _lineIndex);
        Hud?.ShowDialogueLine(speaker, _lines[_lineIndex], ContinueHint);
        Captain?.SetMouseCaptured(false);
        Captain?.SetStoryLocked(true);
    }

    private void HandleConfirm()
    {
        if (_phase == Phase.Choice)
        {
            Choose(_choiceHighlight);
            return;
        }

        AdvanceLine();
    }

    private void AdvanceLine()
    {
        _lineIndex++;
        ArmConfirm();
        if (_lineIndex < _lines.Length)
        {
            ShowCurrentLine();
            return;
        }

        if (_phase == Phase.Greeting)
        {
            ShowChoiceWheel();
            return;
        }

        if (_phase == Phase.Result)
        {
            FinishMeeting();
        }
    }

    private void ShowChoiceWheel()
    {
        _phase = Phase.Choice;
        _choiceHighlight = 0;
        Hud?.ShowDialogueChoices(
            "Captain",
            Chapter3StoryRules.VesperChoicePrompt,
            Chapter3StoryRules.VesperChoiceLabels,
            _choiceHighlight);
        Captain?.SetMouseCaptured(false);
        ArmConfirm();
        GD.Print("The Unbinding: Chapter 3 dialogue wheel ready.");
    }

    private void Choose(int index)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        _choice = Chapter3StoryRules.ClampVesperChoice(index);
        _phase = Phase.Result;
        _lineIndex = 0;
        _lines = Chapter3StoryRules.VesperResultLines(_choice.Value);
        if (Chapter3StoryRules.VesperAddsJournal(_choice.Value) || _curiousFromArrival)
        {
            Hud?.ShowJournalNote(Chapter3StoryRules.CuriousJournalNote);
        }

        var arrival = FirstInGroup<Chapter3ArrivalDirector>("chapter3_arrival");
        arrival?.MarkCuriousExplorer(ChoseCuriousExplorer || _curiousFromArrival);
        ShowCurrentLine();
        ArmConfirm();
        GD.Print($"The Unbinding: Chapter 3 choice — {_choice}.");
    }

    private void FinishMeeting()
    {
        if (_phase == Phase.Complete)
        {
            return;
        }

        _phase = Phase.Complete;
        Hud?.HideDialogue();
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        var encounter = FirstInGroup<Chapter3EncounterDirector>("chapter3_encounter");
        encounter?.BeginFromVesper(ChoseCuriousExplorer || _curiousFromArrival, ChoseDirectPragmatic, ChoseDashingSwashbuckler);
        GD.Print("The Unbinding: Vesper’s greeting is done. The vault lane is ready.");
    }

    private void UpdateVerify(float dt)
    {
        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        _verifyWait = 0.4f;
        ForceConfirmReady();
        if (_phase == Phase.Choice)
        {
            Choose(_verifyChoice);
            return;
        }

        HandleConfirm();
    }
}
