using Godot;
using TheUnbinding.Core;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 2 meeting with Orin. Three voices, every choice continues, then the
/// archive-lens puzzle begins.
/// </summary>
public partial class Chapter2OrinDirector : SceneDirector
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
    private Chapter2StoryRules.OrinChoice? _choice;
    private bool _verify;
    private float _verifyWait;
    private int _verifyChoice = 1;
    private bool _curiousFromArrival;

    public bool ChoseCuriousExplorer => _choice == Chapter2StoryRules.OrinChoice.CuriousExplorer;
    public bool ChoseDirectPragmatic => _choice == Chapter2StoryRules.OrinChoice.DirectPragmatic;
    public bool ChoseDashingSwashbuckler => _choice == Chapter2StoryRules.OrinChoice.DashingSwashbuckler;
    public Chapter2StoryRules.OrinChoice? Choice => _choice;

    protected override string LevelName => "SunkenLibraryLevel";

    public override void _Ready()
    {
        AddToGroup("chapter2_orin");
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
            UpdateChoiceHighlight(ref _choiceHighlight, Chapter2StoryRules.OrinChoiceLabels.Length);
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
        if (_phase != Phase.Choice)
        {
            return;
        }

        if (TryReadChoiceKey(@event, 3, out var index))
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
        _lines = Chapter2StoryRules.OrinGreetingLines();
        Captain?.SetStoryLocked(true);
        ShowCurrentLine();
        ArmConfirm();
        GD.Print("The Unbinding: Orin greets the captain in the Sunken Library.");
        if (_verify)
        {
            _verifyWait = 0.3f;
        }
    }

    private void BindWorld()
    {
        BindCast();
        BindChoices(Choose);

        _verify = ChapterLaunch.IsChapter2VerifyRequested(OS.GetEnvironment);
        _verifyChoice = ChapterLaunch.ParseChapter2Choice(OS.GetEnvironment(ChapterLaunch.Chapter2ChoiceEnvVar));
        if (_verify)
        {
            GD.Print($"The Unbinding: Chapter 2 Orin verify mode on, choice={_verifyChoice}.");
        }
    }

    private void ShowCurrentLine()
    {
        if (_lineIndex < 0 || _lineIndex >= _lines.Length)
        {
            return;
        }

        var speaker = _phase == Phase.Greeting
            ? (_lineIndex == 0 ? "Sunken Library" : "Orin")
            : _choice == null
                ? "Sunken Library"
                : Chapter2StoryRules.OrinResultSpeaker(_choice.Value, _lineIndex);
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
            Chapter2StoryRules.OrinChoicePrompt,
            Chapter2StoryRules.OrinChoiceLabels,
            _choiceHighlight);
        Captain?.SetMouseCaptured(false);
        ArmConfirm();
        GD.Print("The Unbinding: Chapter 2 dialogue wheel ready.");
    }

    private void Choose(int index)
    {
        if (_phase != Phase.Choice)
        {
            return;
        }

        _choice = Chapter2StoryRules.ClampOrinChoice(index);
        _phase = Phase.Result;
        _lineIndex = 0;
        _lines = Chapter2StoryRules.OrinResultLines(_choice.Value);
        if (Chapter2StoryRules.OrinAddsJournal(_choice.Value) || _curiousFromArrival)
        {
            Hud?.ShowJournalNote(Chapter2StoryRules.CuriousJournalNote);
        }

        var arrival = FirstInGroup<Chapter2ArrivalDirector>("chapter2_arrival");
        arrival?.MarkCuriousExplorer(ChoseCuriousExplorer || _curiousFromArrival);
        ShowCurrentLine();
        ArmConfirm();
        GD.Print($"The Unbinding: Chapter 2 choice — {_choice}.");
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
        var puzzle = FirstInGroup<Chapter2PuzzleDirector>("chapter2_puzzle");
        puzzle?.BeginFromOrin(ChoseCuriousExplorer || _curiousFromArrival, ChoseDirectPragmatic);
        GD.Print("The Unbinding: Orin’s greeting is done. The archive lenses are ready.");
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
