using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 3 close: Vesper joins Bramble and Orin as a following companion, then the
/// signal arch points toward Chapter 4, the Glass Garden.
/// </summary>
public partial class Chapter3JoinDirector : SceneDirector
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
    private CompanionFollower? _vesper;
    private StoryInteractable? _heading;
    private string[] _lines = [];
    private int _lineIndex;
    private bool _verify;
    private float _verifyWait;
    private bool _headingRead;

    public bool VesperJoined => _vesper?.CompanionName == "Vesper";
    public bool MilestoneComplete => _phase == Phase.Complete;

    protected override string LevelName => "TwilightBazaarLevel";

    public override void _Ready()
    {
        AddToGroup("chapter3_join");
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
        Captain?.SetStoryLocked(true);
        ShowCurrentLine();
        ArmConfirm();
        GD.Print("The Unbinding: Vesper offers to join The Lantern.");
        if (_verify)
        {
            _verifyWait = 0.3f;
        }
    }

    private void BindWorld()
    {
        BindCast();
        _orin = FirstInGroup<CompanionFollower>("companion_orin");
        _vesper = FirstInGroup<CompanionFollower>("companion_vesper");
        _heading = LevelNode<StoryInteractable>("GlassGardenHeading");
        Rebind(_heading, OnHeadingUsed);
        SetStoryEnabled(_heading, false);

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
        _vesper?.BecomeVesper();
        if (_vesper != null)
        {
            _vesper.FollowEnabled = true;
            _vesper.Visible = true;
            _vesper.SnapToTarget();
        }

        var meetVesper = LevelNode<Node3D>("MeetVesper");
        if (meetVesper != null)
        {
            meetVesper.Visible = false;
        }

        Hud?.HideDialogue();
        _phase = Phase.Heading;
        _lineIndex = 0;
        _lines = Chapter3StoryRules.Chapter4HeadingLines();
        ShowCurrentLine();
        ArmConfirm();
        GD.Print("The Unbinding: Vesper joins the party and follows behind Bramble and Orin.");
    }

    private void OnHeadingUsed(StoryInteractable _)
    {
        if (_phase != Phase.Complete)
        {
            _heading?.Rearm();
            return;
        }

        if (!Chapter3StoryRules.HeadingLocksOnUse(_headingRead))
        {
            _headingRead = true;
            if (_heading != null)
            {
                _heading.Prompt = Chapter3StoryRules.HeadingPrompt(true);
                _heading.Rearm();
            }

            Hud?.ShowJournalNote("Heading: Glass Garden. The quiet realm waits beyond the signal arch.");
            Hud?.ShowFeedback("The Glass Garden heading is read. Interact again when you are ready to set course.", 7.5f);
            GD.Print("The Unbinding: Glass Garden heading read. It can be locked with another deliberate interaction.");
            return;
        }

        var staysInChapter3 = _verify && !ChapterLaunch.IsChapter3ToChapter4VerifyRequested(OS.GetEnvironment);
        if (Chapter3StoryRules.ShouldEnterChapter4AfterHeading(_headingRead, staysInChapter3))
        {
            GD.Print("The Unbinding: leaving the Twilight Bazaar for Chapter 4, the Glass Garden.");
            GetTree().ChangeSceneToFile(ChapterLaunch.Chapter4ScenePath);
            return;
        }

        _heading?.Rearm();
        Hud?.ShowFeedback("Chapter 3 verify stays at the Twilight Bazaar signal arch.", 7.5f);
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
            _heading.Prompt = Chapter3StoryRules.HeadingPrompt(false);
        }

        Hud?.ShowJournalNote("Chapter 3 rests. Vesper is aboard. The Glass Garden is the next heading.");
        Hud?.ShowFeedback(
            "Vesper follows with Bramble and Orin. Walk the bazaar if you like. Read the Glass Garden heading, then interact again to set course.",
            9f);
        GD.Print("The Unbinding: Chapter 3 milestone complete. Vesper, Orin, and Bramble follow. The Glass Garden heading is ready.");
        if (_verify)
        {
            if (ChapterLaunch.IsChapter3ToChapter4VerifyRequested(OS.GetEnvironment))
            {
                _heading?.Interact();
                _heading?.Interact();
                return;
            }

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
        var encounter = FirstInGroup<Chapter3EncounterDirector>("chapter3_encounter");
        var vesper = FirstInGroup<Chapter3VesperDirector>("chapter3_vesper");
        var hintOk = encounter?.VerifyHintSatisfied == true;
        var driven = encounter?.RuffiansDrivenOff == true;
        var solved = encounter?.PuzzleSolved == true;
        var joined = VesperJoined && Companion?.CompanionName == "Bramble" && _orin?.CompanionName == "Orin";
        var chose = vesper?.Choice != null;
        var ready = hintOk && driven && solved && joined && chose && _phase == Phase.Complete;
        GD.Print(ready
            ? $"The Unbinding: Chapter 3 verify finished after Vesper, the vault, and the join. choice={vesper?.Choice} hint={(encounter?.HintLevel ?? 0)} headingRead={_headingRead}."
            : "The Unbinding: Chapter 3 verify finished with a missing beat.");
        GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
    }
}
