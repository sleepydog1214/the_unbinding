using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 3 close: Vesper joins Bramble and Orin as a following companion, then the
/// signal arch points toward Chapter 4, the Glass Garden.
/// </summary>
public partial class Chapter3JoinDirector : Node3D
{
    private enum Phase
    {
        Waiting,
        Join,
        Heading,
        Complete
    }

    private Phase _phase = Phase.Waiting;
    private PlayerController? _player;
    private HudController? _hud;
    private CompanionFollower? _bramble;
    private CompanionFollower? _orin;
    private CompanionFollower? _vesper;
    private StoryInteractable? _heading;
    private string[] _lines = [];
    private int _lineIndex;
    private readonly ConfirmGate _confirmGate = new();
    private bool _verify;
    private float _verifyWait;
    private bool _headingRead;

    public bool VesperJoined => _vesper?.CompanionName == "Vesper";
    public bool MilestoneComplete => _phase == Phase.Complete;

    public override void _Ready()
    {
        AddToGroup("chapter3_join");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        _confirmGate.Tick(dt);

        if (_phase is Phase.Join or Phase.Heading)
        {
            if (WantsConfirm())
            {
                AdvanceLine();
            }
        }

        if (_verify)
        {
            UpdateVerify(dt);
        }
    }

    public void BeginAfterEncounter(bool curiousExplorer)
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        _ = curiousExplorer;
        _phase = Phase.Join;
        _lineIndex = 0;
        _lines = Chapter3StoryRules.JoinLines();
        _player?.SetStoryLocked(true);
        ShowCurrentLine();
        ArmConfirmGate();
        GD.Print("The Unbinding: Vesper offers to join The Lantern.");
        if (_verify)
        {
            _verifyWait = 0.3f;
        }
    }

    private void BindWorld()
    {
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        _bramble = GetTree().GetFirstNodeInGroup("companion") as CompanionFollower;
        _orin = GetTree().GetFirstNodeInGroup("companion_orin") as CompanionFollower;
        _vesper = GetTree().GetFirstNodeInGroup("companion_vesper") as CompanionFollower;
        _heading = GetNodeOrNull<StoryInteractable>("../TwilightBazaarLevel/GlassGardenHeading");
        if (_heading != null)
        {
            _heading.Activated -= OnHeadingUsed;
            _heading.Activated += OnHeadingUsed;
            _heading.StoryEnabled = false;
        }

        _verify = ChapterLaunch.IsChapter3VerifyRequested(OS.GetEnvironment);
        if (_verify)
        {
            GD.Print("The Unbinding: Chapter 3 join verify mode on.");
        }
    }

    private void ShowCurrentLine()
    {
        if (_lineIndex < 0 || _lineIndex >= _lines.Length)
        {
            return;
        }

        var speaker = _phase == Phase.Heading
            ? (_lineIndex == 1 ? "Orin" : "Twilight Bazaar")
            : _lineIndex switch
            {
                1 => "Vesper",
                2 => "Orin",
                _ => "Twilight Bazaar"
            };
        _hud?.ShowDialogueLine(speaker, _lines[_lineIndex], "Space  /  Click  /  A     Continue");
        _player?.SetMouseCaptured(false);
        _player?.SetStoryLocked(true);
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

        if (_phase == Phase.Join)
        {
            FinishJoin();
            return;
        }

        if (_phase == Phase.Heading)
        {
            FinishMilestone();
        }
    }

    private void FinishJoin()
    {
        _vesper?.BecomeVesper();
        if (_vesper != null)
        {
            _vesper.FollowEnabled = true;
            _vesper.Visible = true;
            _vesper.SnapToTarget();
        }

        var meetVesper = GetNodeOrNull<Node3D>("../TwilightBazaarLevel/MeetVesper");
        if (meetVesper != null)
        {
            meetVesper.Visible = false;
        }

        _hud?.HideDialogue();
        _phase = Phase.Heading;
        _lineIndex = 0;
        _lines = Chapter3StoryRules.Chapter4HeadingLines();
        ShowCurrentLine();
        ArmConfirmGate();
        GD.Print("The Unbinding: Vesper joins the party and follows behind Bramble and Orin.");
    }

    private void OnHeadingUsed(StoryInteractable _)
    {
        _heading?.Rearm();
        _headingRead = true;
        _hud?.ShowJournalNote("Heading: Glass Garden. The next realm can wait. Chapter 4 is not underway yet.");
        _hud?.ShowFeedback("The signal arch points toward the Glass Garden. Chapter 4 stays ahead.", 7.5f);
        GD.Print("The Unbinding: Glass Garden heading read. Chapter 4 is not built.");
    }

    private void FinishMilestone()
    {
        if (_phase == Phase.Complete)
        {
            return;
        }

        _phase = Phase.Complete;
        _hud?.HideDialogue();
        _player?.SetStoryLocked(false);
        _player?.SetMouseCaptured(true);
        if (_heading != null)
        {
            _heading.StoryEnabled = true;
            _heading.Rearm();
            _heading.Prompt = Chapter3StoryRules.HeadingPrompt(false);
        }

        _hud?.ShowJournalNote("Chapter 3 rests. Vesper is aboard. The Glass Garden is the next heading.");
        _hud?.ShowFeedback(
            "Vesper follows with Bramble and Orin. Walk the bazaar if you like. The signal arch points toward Chapter 4, the Glass Garden.",
            9f);
        GD.Print("The Unbinding: Chapter 3 milestone complete. Vesper, Orin, and Bramble follow. Chapter 4 stays ahead.");
        if (_verify)
        {
            FinishVerify();
        }
    }

    private void UpdateVerify(float dt)
    {
        if (_phase is not (Phase.Join or Phase.Heading))
        {
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        _confirmGate.ForceReady();
        AdvanceLine();
        _verifyWait = 0.35f;
    }

    private void FinishVerify()
    {
        var encounter = GetTree().GetFirstNodeInGroup("chapter3_encounter") as Chapter3EncounterDirector;
        var vesper = GetTree().GetFirstNodeInGroup("chapter3_vesper") as Chapter3VesperDirector;
        var hintOk = encounter?.VerifyHintSatisfied == true;
        var driven = encounter?.RuffiansDrivenOff == true;
        var solved = encounter?.PuzzleSolved == true;
        var joined = VesperJoined && _bramble?.CompanionName == "Bramble" && _orin?.CompanionName == "Orin";
        var chose = vesper?.Choice != null;
        var ready = hintOk && driven && solved && joined && chose && _phase == Phase.Complete;
        GD.Print(ready
            ? $"The Unbinding: Chapter 3 verify finished after Vesper, the vault, and the join. choice={vesper?.Choice} hint={(encounter?.HintLevel ?? 0)} headingRead={_headingRead}."
            : "The Unbinding: Chapter 3 verify finished with a missing beat.");
        GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
    }

    private bool WantsConfirm()
    {
        var held = Input.IsActionPressed("confirm") || Input.IsActionPressed("interact");
        var justPressed = Input.IsActionJustPressed("confirm") || Input.IsActionJustPressed("interact");
        return _confirmGate.TryConsume(held, justPressed);
    }

    private void ArmConfirmGate()
    {
        _confirmGate.Arm();
    }
}
