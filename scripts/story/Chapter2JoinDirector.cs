using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 2 close: Orin joins Bramble as a following companion, then the
/// waystone points toward Chapter 3, the Twilight Bazaar.
/// </summary>
public partial class Chapter2JoinDirector : SceneDirector
{
    private enum Phase
    {
        Waiting,
        Join,
        Heading,
        Complete
    }

    private Phase _phase = Phase.Waiting;
    private CompanionFollower? _orin;
    private StoryInteractable? _heading;
    private string[] _lines = [];
    private int _lineIndex;
    private bool _verify;
    private float _verifyWait;
    private bool _headingRead;

    public bool OrinJoined => _orin?.CompanionName == "Orin";
    public bool MilestoneComplete => _phase == Phase.Complete;

    protected override string LevelName => "SunkenLibraryLevel";

    public override void _Ready()
    {
        AddToGroup("chapter2_join");
        CallDeferred(nameof(BindWorld));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        TickConfirm(dt);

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

    public void BeginAfterPuzzle(bool curiousExplorer)
    {
        if (_phase != Phase.Waiting)
        {
            return;
        }

        BindWorld();
        _ = curiousExplorer;
        _phase = Phase.Join;
        _lineIndex = 0;
        _lines = Chapter2StoryRules.JoinLines();
        Captain?.SetStoryLocked(true);
        ShowCurrentLine();
        ArmConfirm();
        GD.Print("The Unbinding: Orin offers to join The Lantern.");
        if (_verify)
        {
            _verifyWait = 0.3f;
        }
    }

    private void BindWorld()
    {
        BindCast();
        _orin = FirstInGroup<CompanionFollower>("companion_orin");
        _heading = LevelNode<StoryInteractable>("TwilightHeading");
        Rebind(_heading, OnHeadingUsed);
        SetStoryEnabled(_heading, false);

        _verify = ChapterLaunch.IsChapter2VerifyRequested(OS.GetEnvironment);
        if (_verify)
        {
            GD.Print("The Unbinding: Chapter 2 join verify mode on.");
        }
    }

    private void ShowCurrentLine()
    {
        if (_lineIndex < 0 || _lineIndex >= _lines.Length)
        {
            return;
        }

        var speaker = _phase == Phase.Heading
            ? (_lineIndex == 1 ? "Orin" : "Sunken Library")
            : _lineIndex switch
            {
                1 => "Orin",
                2 => "Bramble",
                _ => "Sunken Library"
            };
        Hud?.ShowDialogueLine(speaker, _lines[_lineIndex], ContinueHint);
        Captain?.SetMouseCaptured(false);
        Captain?.SetStoryLocked(true);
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
        _orin?.BecomeOrin();
        if (_orin != null)
        {
            _orin.FollowEnabled = true;
            _orin.Visible = true;
            _orin.SnapToTarget();
        }

        var meetOrin = LevelNode<Node3D>("MeetOrin");
        if (meetOrin != null)
        {
            meetOrin.Visible = false;
        }

        Hud?.HideDialogue();
        _phase = Phase.Heading;
        _lineIndex = 0;
        _lines = Chapter2StoryRules.Chapter3HeadingLines();
        ShowCurrentLine();
        ArmConfirm();
        GD.Print("The Unbinding: Orin joins the party and follows beside Bramble.");
    }

    private void OnHeadingUsed(StoryInteractable _)
    {
        _heading?.Rearm();
        _headingRead = true;
        Hud?.ShowJournalNote("Heading: Twilight Bazaar. Vesper is said to keep a stall there. Chapter 3 is not underway yet.");
        Hud?.ShowFeedback("The waystone points toward the Twilight Bazaar. Chapter 3 stays ahead.", 7.5f);
        GD.Print("The Unbinding: Twilight Bazaar heading read. Chapter 3 is not built.");
    }

    private void FinishMilestone()
    {
        if (_phase == Phase.Complete)
        {
            return;
        }

        _phase = Phase.Complete;
        Hud?.HideDialogue();
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        if (_heading != null)
        {
            _heading.StoryEnabled = true;
            _heading.Rearm();
        }

        Hud?.ShowJournalNote("Chapter 2 rests. Orin is aboard. The Twilight Bazaar is the next heading.");
        Hud?.ShowFeedback(
            "Orin follows with Bramble. Walk the library if you like. The waystone points toward Chapter 3, the Twilight Bazaar.",
            9f);
        GD.Print("The Unbinding: Chapter 2 milestone complete. Orin and Bramble follow. Chapter 3 stays ahead.");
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

        ForceConfirmReady();
        AdvanceLine();
        _verifyWait = 0.35f;
    }

    private void FinishVerify()
    {
        var puzzle = FirstInGroup<Chapter2PuzzleDirector>("chapter2_puzzle");
        var orin = FirstInGroup<Chapter2OrinDirector>("chapter2_orin");
        var hintOk = puzzle?.VerifyHintSatisfied == true;
        var solved = puzzle?.PuzzleSolved == true;
        var joined = OrinJoined && Companion?.CompanionName == "Bramble";
        var chose = orin?.Choice != null;
        var ready = hintOk && solved && joined && chose && _phase == Phase.Complete;
        GD.Print(ready
            ? $"The Unbinding: Chapter 2 verify finished after Orin, the lenses, and the join. choice={orin?.Choice} hint={(puzzle?.HintLevel ?? 0)} headingRead={_headingRead}."
            : "The Unbinding: Chapter 2 verify finished with a missing beat.");
        GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
    }
}
