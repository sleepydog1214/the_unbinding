using Godot;
using TheUnbinding.Core;
using TheUnbinding.Player;
using TheUnbinding.Ui;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 3 meeting with Vesper. Three voices, every choice continues, then the
/// bazaar encounter begins.
/// </summary>
public partial class Chapter3VesperDirector : Node3D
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
    private PlayerController? _player;
    private HudController? _hud;
    private string[] _lines = [];
    private int _lineIndex;
    private int _choiceHighlight;
    private readonly ConfirmGate _confirmGate = new();
    private bool _navHeld;
    private Chapter3StoryRules.VesperChoice? _choice;
    private bool _verify;
    private float _verifyWait;
    private int _verifyChoice = 1;
    private bool _hudBound;
    private bool _curiousFromArrival;

    public bool ChoseCuriousExplorer => _choice == Chapter3StoryRules.VesperChoice.CuriousExplorer;
    public bool ChoseDirectPragmatic => _choice == Chapter3StoryRules.VesperChoice.DirectPragmatic;
    public bool ChoseDashingSwashbuckler => _choice == Chapter3StoryRules.VesperChoice.DashingSwashbuckler;
    public Chapter3StoryRules.VesperChoice? Choice => _choice;

    public override void _Ready()
    {
        AddToGroup("chapter3_vesper");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        _confirmGate.Tick(dt);

        if (_phase is Phase.Waiting or Phase.Complete)
        {
            return;
        }

        if (_phase == Phase.Choice)
        {
            UpdateChoiceNavigation();
        }

        if (WantsConfirm())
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

        if (@event is InputEventKey { Pressed: true, Echo: false } key)
        {
            if (key.PhysicalKeycode is Key.Key1 or Key.Kp1)
            {
                Choose(0);
                GetViewport().SetInputAsHandled();
            }
            else if (key.PhysicalKeycode is Key.Key2 or Key.Kp2)
            {
                Choose(1);
                GetViewport().SetInputAsHandled();
            }
            else if (key.PhysicalKeycode is Key.Key3 or Key.Kp3)
            {
                Choose(2);
                GetViewport().SetInputAsHandled();
            }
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
        _player?.SetStoryLocked(true);
        ShowCurrentLine();
        ArmConfirmGate();
        GD.Print("The Unbinding: Vesper greets the captain in the Twilight Bazaar.");
        if (_verify)
        {
            _verifyWait = 0.3f;
        }
    }

    private void BindWorld()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        if (_hud != null && !_hudBound)
        {
            _hud.DialogueChoicePressed += Choose;
            _hudBound = true;
        }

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
        _hud?.ShowDialogueLine(speaker, _lines[_lineIndex], "Space  /  Click  /  A     Continue");
        _player?.SetMouseCaptured(false);
        _player?.SetStoryLocked(true);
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
        ArmConfirmGate();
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
        _hud?.ShowDialogueChoices(
            "Captain",
            Chapter3StoryRules.VesperChoicePrompt,
            Chapter3StoryRules.VesperChoiceLabels,
            _choiceHighlight);
        _player?.SetMouseCaptured(false);
        ArmConfirmGate();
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
            _hud?.ShowJournalNote(Chapter3StoryRules.CuriousJournalNote);
        }

        var arrival = GetTree().GetFirstNodeInGroup("chapter3_arrival") as Chapter3ArrivalDirector;
        arrival?.MarkCuriousExplorer(ChoseCuriousExplorer || _curiousFromArrival);
        ShowCurrentLine();
        ArmConfirmGate();
        GD.Print($"The Unbinding: Chapter 3 choice — {_choice}.");
    }

    private void FinishMeeting()
    {
        if (_phase == Phase.Complete)
        {
            return;
        }

        _phase = Phase.Complete;
        _hud?.HideDialogue();
        _player?.SetStoryLocked(false);
        _player?.SetMouseCaptured(true);
        var encounter = GetTree().GetFirstNodeInGroup("chapter3_encounter") as Chapter3EncounterDirector;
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
        _confirmGate.ForceReady();
        if (_phase == Phase.Choice)
        {
            Choose(_verifyChoice);
            return;
        }

        HandleConfirm();
    }

    private void UpdateChoiceNavigation()
    {
        var axis = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var look = Input.GetVector("look_left", "look_right", "look_up", "look_down");
        var vertical = ChoiceNavigation.DominantVertical(axis.Y, look.Y);
        if (!ChoiceNavigation.AxisEngaged(vertical))
        {
            _navHeld = false;
            return;
        }

        if (_navHeld)
        {
            return;
        }

        _navHeld = true;
        _choiceHighlight = ChoiceNavigation.Step(_choiceHighlight, 3, vertical);
        _hud?.SetDialogueChoiceHighlight(_choiceHighlight);
    }

    private bool WantsConfirm()
    {
        var held = Input.IsActionPressed("confirm") || Input.IsActionPressed("interact");
        var confirmPressed = Input.IsActionJustPressed("confirm") || Input.IsActionJustPressed("interact");
        if (!_confirmGate.TryConsume(held, confirmPressed))
        {
            return false;
        }

        if (_phase == Phase.Choice && MouseConfirmOnly())
        {
            return false;
        }

        return true;
    }

    private static bool MouseConfirmOnly()
    {
        if (!Input.IsMouseButtonPressed(MouseButton.Left))
        {
            return false;
        }

        return !Input.IsPhysicalKeyPressed(Key.Space)
            && !Input.IsPhysicalKeyPressed(Key.Enter)
            && !Input.IsPhysicalKeyPressed(Key.E)
            && !AnyJoyConfirmPressed();
    }

    private static bool AnyJoyConfirmPressed()
    {
        foreach (var device in Input.GetConnectedJoypads())
        {
            if (Input.IsJoyButtonPressed(device, JoyButton.A) || Input.IsJoyButtonPressed(device, JoyButton.X))
            {
                return true;
            }
        }

        return false;
    }

    private void ArmConfirmGate()
    {
        _confirmGate.Arm();
    }
}
