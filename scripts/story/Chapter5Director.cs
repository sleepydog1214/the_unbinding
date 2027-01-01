using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 5 arrival and the first Clockwork Foundry mechanism milestone.
/// </summary>
public partial class Chapter5Director : SceneDirector
{
    private enum Phase
    {
        Opening,
        Explore,
        Complete
    }

    private const float OpeningSettleSeconds = 3.2f;
    private static readonly Vector3 FoundrySpawn = new(0f, 0.12f, 8.8f);

    private readonly Chapter5Mechanism _mechanism = new();
    private Phase _phase = Phase.Opening;
    private CompanionFollower? _orin;
    private CompanionFollower? _vesper;
    private StoryInteractable? _ledger;
    private StoryInteractable? _steamValve;
    private StoryInteractable? _flywheel;
    private StoryInteractable? _hintLectern;
    private StoryInteractable? _heading;
    private float _openingElapsed;
    private float _verifyWait;
    private bool _verify;
    private bool _verifyHint;
    private bool _hintRead;
    private bool _handoffVerify;
    private bool _verifyComplete;
    private bool _headingRead;
    private bool _headingLocked;

    public bool MilestoneComplete => _phase == Phase.Complete && _mechanism.IsComplete;
    public bool CrewReady => Companion?.CompanionName == "Bramble"
        && _orin?.CompanionName == "Orin"
        && _vesper?.CompanionName == "Vesper";

    protected override string LevelName => "ClockworkFoundryLevel";

    public override void _Ready()
    {
        AddToGroup("chapter5_story");
        CallDeferred(nameof(BeginScene));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        TickConfirm(dt);

        if (_phase == Phase.Opening)
        {
            UpdateOpening(dt);
            if (WantsConfirm())
            {
                FinishOpening();
            }
        }

        if (_verify)
        {
            UpdateVerify(dt);
        }
    }

    private void BeginScene()
    {
        BindWorld();
        PrepareCrew();
        if (Captain != null)
        {
            Captain.RespawnPosition = FoundrySpawn;
            Captain.PlaceAt(FoundrySpawn);
            Captain.SetStoryLocked(true);
        }

        SnapCrew();
        StartCutsceneCamera("FoundryOpeningCamera", 62f, new Vector3(9f, 7f, 15f), new Vector3(0f, 1.8f, -5f));
        Hud?.ShowOpeningBeat(Chapter5StoryRules.ArrivalText, SkipHint);
        ArmConfirm();
        _verify = ChapterLaunch.IsChapter5VerifyRequested(OS.GetEnvironment);
        _verifyHint = ChapterLaunch.IsChapter5HintRequested(OS.GetEnvironment);
        _handoffVerify = ChapterLaunch.IsChapter5ToChapter6VerifyRequested(OS.GetEnvironment);
        if (_verify)
        {
            _openingElapsed = OpeningSettleSeconds;
            _verifyWait = 0.35f;
            GD.Print("The Unbinding: Chapter 5 arrival verify mode on.");
        }

        GD.Print("The Unbinding: Chapter 5 begins in the Clockwork Foundry. Bramble, Orin, and Vesper arrive with the captain.");
    }

    private void BindWorld()
    {
        BindCast();
        _orin = FirstInGroup<CompanionFollower>("companion_orin");
        _vesper = FirstInGroup<CompanionFollower>("companion_vesper");
        _ledger = LevelNode<StoryInteractable>("NetworkLedger");
        _steamValve = LevelNode<StoryInteractable>("SteamValve");
        _flywheel = LevelNode<StoryInteractable>("FlywheelRelease");
        _hintLectern = LevelNode<StoryInteractable>("OrinFoundryHint");
        _heading = LevelNode<StoryInteractable>("MirrorCoastHeading");
        Rebind(_ledger, OnLedgerUsed);
        Rebind(_steamValve, OnSteamUsed);
        Rebind(_flywheel, OnFlywheelUsed);
        Rebind(_hintLectern, OnHintUsed);
        Rebind(_heading, OnHeadingUsed);
        SetStoryEnabled(_ledger, false);
        SetStoryEnabled(_steamValve, false);
        SetStoryEnabled(_flywheel, false);
        SetStoryEnabled(_hintLectern, false);
        SetStoryEnabled(_heading, false);
        _verify = ChapterLaunch.IsChapter5VerifyRequested(OS.GetEnvironment);
        _verifyHint = ChapterLaunch.IsChapter5HintRequested(OS.GetEnvironment);
        _handoffVerify = ChapterLaunch.IsChapter5ToChapter6VerifyRequested(OS.GetEnvironment);
    }

    private void PrepareCrew()
    {
        Companion?.BecomeBramble();
        _orin?.BecomeOrin();
        _vesper?.BecomeVesper();
        SetFollowing(Companion);
        SetFollowing(_orin);
        SetFollowing(_vesper);
    }

    private static void SetFollowing(CompanionFollower? companion)
    {
        if (companion == null)
        {
            return;
        }

        companion.FollowEnabled = true;
        companion.Visible = true;
    }

    private void SnapCrew()
    {
        Companion?.SnapToTarget();
        _orin?.SnapToTarget();
        _vesper?.SnapToTarget();
    }

    private void UpdateOpening(float dt)
    {
        if (CutsceneCamera == null || CaptainCamera == null)
        {
            FinishOpening();
            return;
        }

        _openingElapsed += dt;
        var t = Mathf.Clamp(_openingElapsed / OpeningSettleSeconds, 0f, 1f);
        t = t * t * (3f - 2f * t);
        var fromPosition = new Vector3(9f, 7f, 15f);
        CutsceneCamera.GlobalPosition = fromPosition.Lerp(CaptainCamera.GlobalPosition, t);
        var lookFrom = new Vector3(0f, 1.8f, -5f);
        var lookTo = Captain?.GlobalPosition + new Vector3(0f, 1.4f, -2.4f) ?? lookFrom;
        CutsceneCamera.LookAt(lookFrom.Lerp(lookTo, t), Vector3.Up);

        if (_openingElapsed >= OpeningSettleSeconds)
        {
            FinishOpening();
        }
    }

    private void FinishOpening()
    {
        if (_phase != Phase.Opening)
        {
            return;
        }

        EndCutsceneCamera();
        Hud?.HideOpeningBeat();
        Captain?.SetStoryLocked(false);
        Captain?.SetMouseCaptured(true);
        _phase = Phase.Explore;
        SetStoryEnabled(_ledger, true);
        SetStoryEnabled(_steamValve, true);
        SetStoryEnabled(_flywheel, true);
        SetStoryEnabled(_hintLectern, true);
        Hud?.ShowFeedback(Chapter5StoryRules.ExploreText, 10f);
        GD.Print("The Unbinding: Chapter 5 foundry control returns. The ledger, steam valve, flywheel, and optional hint are ready.");
    }

    private void OnLedgerUsed(StoryInteractable _)
    {
        if (_phase == Phase.Opening)
        {
            _ledger?.Rearm();
            return;
        }

        _ledger?.Rearm();
        if (_mechanism.ReadLedger())
        {
            if (_ledger != null)
            {
                _ledger.Prompt = "Review the old-network ledger";
                _ledger.Feedback = Chapter5StoryRules.LedgerFeedback;
            }

            Hud?.ShowFeedback(Chapter5StoryRules.LedgerFeedback, 10f);
            Hud?.ShowJournalNote("Chapter 5: The old network drew power from one realm to light another. The foundry has a quiet return pipe.");
            GD.Print("The Unbinding: Chapter 5 old-network ledger read; the foundry's cost is understood.");
            return;
        }

        Hud?.ShowFeedback(Chapter5StoryRules.LedgerFeedback, 8f);
    }

    private void OnSteamUsed(StoryInteractable _)
    {
        if (_phase == Phase.Opening)
        {
            _steamValve?.Rearm();
            return;
        }

        _steamValve?.Rearm();
        if (!_mechanism.LedgerRead)
        {
            Hud?.ShowFeedback(Chapter5StoryRules.SteamNeedsLedgerFeedback, 8f);
            GD.Print("The Unbinding: Chapter 5 steam valve waited for the old-network ledger; no progress changed.");
            return;
        }

        if (_mechanism.DivertSteam())
        {
            if (_steamValve != null)
            {
                _steamValve.Prompt = "Check the quiet return pipe";
                _steamValve.Feedback = Chapter5StoryRules.SteamDivertedFeedback;
            }

            Hud?.ShowFeedback(Chapter5StoryRules.SteamDivertedFeedback, 8f);
            Hud?.ShowJournalNote("Chapter 5: Steam now runs through the quiet return pipe.");
            GD.Print("The Unbinding: Chapter 5 steam diverted safely to the quiet return pipe.");
            return;
        }

        Hud?.ShowFeedback(Chapter5StoryRules.SteamDivertedFeedback, 8f);
    }

    private void OnFlywheelUsed(StoryInteractable _)
    {
        if (_phase == Phase.Opening)
        {
            _flywheel?.Rearm();
            return;
        }

        _flywheel?.Rearm();
        if (!_mechanism.SteamDiverted)
        {
            Hud?.ShowFeedback(Chapter5StoryRules.FlywheelNeedsSteamFeedback, 8f);
            GD.Print("The Unbinding: Chapter 5 flywheel waited for safe steam diversion; no progress changed.");
            return;
        }

        if (_mechanism.ReleaseFlywheel())
        {
            _phase = Phase.Complete;
            SetStoryEnabled(_heading, true);
            if (_flywheel != null)
            {
                _flywheel.Prompt = "Listen to the released flywheel";
                _flywheel.Feedback = Chapter5StoryRules.CompletionFeedback;
            }

            Hud?.ShowFeedback(Chapter5StoryRules.CompletionFeedback, 10f);
            Hud?.ShowJournalNote("Chapter 5: The foundry’s flywheel turns freely without drawing power from another realm.");
            GD.Print("The Unbinding: Chapter 5 foundry milestone complete; the ledger was read, steam diverted, and flywheel released.");
            return;
        }

        Hud?.ShowFeedback(Chapter5StoryRules.CompletionFeedback, 8f);
    }

    private void OnHintUsed(StoryInteractable _)
    {
        _hintRead = true;
        _hintLectern?.Rearm();
        Hud?.ShowFeedback(Chapter5StoryRules.MechanismHint(_mechanism), 8f);
        GD.Print("The Unbinding: Orin offered an optional Clockwork Foundry hint. Mechanism progress is unchanged.");
    }

    private void OnHeadingUsed(StoryInteractable _)
    {
        if (!Chapter5StoryRules.CanReadChapter6Heading(_mechanism.IsComplete))
        {
            _heading?.Rearm();
            return;
        }

        if (!_headingRead)
        {
            _headingRead = true;
            if (_heading != null)
            {
                _heading.Prompt = Chapter5StoryRules.Chapter6HeadingPrompt(true);
                _heading.Feedback = string.Join(" ", Chapter5StoryRules.Chapter6HeadingLines());
                _heading.Rearm();
            }

            Hud?.ShowFeedback(string.Join(" ", Chapter5StoryRules.Chapter6HeadingLines()), 12f);
            Hud?.ShowJournalNote("Heading read: the Mirror Coast. The reflected shore waits beyond the Foundry.");
            GD.Print("The Unbinding: Chapter 5 Mirror Coast heading read. It can be locked with a second interaction.");
            return;
        }

        _headingLocked = true;
        _heading?.Rearm();
        GD.Print("The Unbinding: Chapter 5 Mirror Coast heading locked.");
        var staysInChapter5 = _verify && !_handoffVerify;
        if (Chapter5StoryRules.ShouldEnterChapter6AfterHeading(_headingLocked, staysInChapter5))
        {
            GD.Print("The Unbinding: leaving the Clockwork Foundry for Chapter 6, the Mirror Coast.");
            GetTree().ChangeSceneToFile(ChapterLaunch.Chapter6ScenePath);
            return;
        }

        Hud?.ShowFeedback("The Mirror Coast heading is locked. The Clockwork Foundry milestone remains here.", 8f);
        GD.Print("The Unbinding: Chapter 5 verify kept the Mirror Coast heading at the Foundry boundary.");
    }

    private void UpdateVerify(float dt)
    {
        if (_phase == Phase.Opening)
        {
            FinishOpening();
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        _verifyWait = 0.3f;
        if (_verifyHint && !_hintRead)
        {
            InteractForVerify(_hintLectern);
            return;
        }

        if (_phase == Phase.Explore)
        {
            if (!_mechanism.LedgerRead)
            {
                InteractForVerify(_ledger);
                return;
            }

            if (!_mechanism.SteamDiverted)
            {
                InteractForVerify(_steamValve);
                return;
            }

            if (!_mechanism.IsComplete)
            {
                InteractForVerify(_flywheel);
                return;
            }
        }

        if (_phase == Phase.Complete)
        {
            if (!_handoffVerify)
            {
                _flywheel?.Interact();
                FinishVerify();
                return;
            }

            if (!_verifyComplete)
            {
                _verifyComplete = FinishVerify(handoff: true);
                if (!_verifyComplete)
                {
                    return;
                }
            }

            InteractForVerify(_heading);
        }
    }

    private void InteractForVerify(StoryInteractable? interactable)
    {
        if (interactable == null)
        {
            return;
        }

        Captain?.PlaceAt(interactable.GlobalPosition + new Vector3(0f, 0.12f, 1.7f));
        SnapCrew();
        interactable.Interact();
    }

    private bool FinishVerify(bool handoff = false)
    {
        var ready = CrewReady && _mechanism.IsComplete && _mechanism.LedgerRead && _mechanism.SteamDiverted
            && (!_verifyHint || _hintRead) && _phase == Phase.Complete && (!handoff || _heading != null);
        GD.Print(ready
            ? $"The Unbinding: Chapter 5 verify finished after the ledger, safe steam diversion, flywheel release, and all companions. hint={_hintRead}."
            : $"The Unbinding: Chapter 5 verify finished with a missing beat. crew={CrewReady} ledger={_mechanism.LedgerRead} steam={_mechanism.SteamDiverted} flywheel={_mechanism.IsComplete} hint={_hintRead}.");
        if (!ready || !handoff)
        {
            GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
        }

        return ready;
    }
}