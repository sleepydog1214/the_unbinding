using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 6 arrival and the first Mirror Coast mechanism milestone.
/// </summary>
public partial class Chapter6Director : SceneDirector
{
    private enum Phase
    {
        Opening,
        Explore,
        Complete
    }

    private const float OpeningSettleSeconds = 3.2f;
    private static readonly Vector3 CoastSpawn = new(0f, 0.12f, 8.1f);

    private readonly Chapter6Mechanism _mechanism = new();
    private Phase _phase = Phase.Opening;
    private CompanionFollower? _orin;
    private CompanionFollower? _vesper;
    private MirrorCoastLevel? _level;
    private StoryInteractable? _tideMarker;
    private StoryInteractable? _mirror;
    private StoryInteractable? _crossing;
    private StoryInteractable? _hintLectern;
    private float _openingElapsed;
    private float _verifyWait;
    private bool _verify;
    private bool _verifyHint;
    private bool _hintRead;

    public int MirrorTurns => _mechanism.MirrorTurns;
    public bool MilestoneComplete => _phase == Phase.Complete && _mechanism.IsComplete;
    public bool CrewReady => Companion?.CompanionName == "Bramble"
        && _orin?.CompanionName == "Orin"
        && _vesper?.CompanionName == "Vesper";

    protected override string LevelName => "MirrorCoastLevel";

    public override void _Ready()
    {
        AddToGroup("chapter6_story");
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
            Captain.RespawnPosition = CoastSpawn;
            Captain.PlaceAt(CoastSpawn);
            Captain.SetStoryLocked(true);
        }

        SnapCrew();
        StartCutsceneCamera("CoastOpeningCamera", 62f, new Vector3(10f, 7f, 15f), new Vector3(0f, 1.8f, -5f));
        Hud?.ShowOpeningBeat(Chapter6StoryRules.ArrivalText, SkipHint);
        ArmConfirm();
        _verify = ChapterLaunch.IsChapter6VerifyRequested(OS.GetEnvironment);
        _verifyHint = ChapterLaunch.IsChapter6HintRequested(OS.GetEnvironment);
        if (_verify)
        {
            _openingElapsed = OpeningSettleSeconds;
            _verifyWait = 0.35f;
            GD.Print("The Unbinding: Chapter 6 arrival verify mode on.");
        }

        GD.Print("The Unbinding: Chapter 6 begins on the Mirror Coast. Bramble, Orin, and Vesper arrive with the captain.");
    }

    private void BindWorld()
    {
        BindCast();
        _orin = FirstInGroup<CompanionFollower>("companion_orin");
        _vesper = FirstInGroup<CompanionFollower>("companion_vesper");
        _level = GetNodeOrNull<MirrorCoastLevel>($"../{LevelName}");
        _tideMarker = LevelNode<StoryInteractable>("TideMarker");
        _mirror = LevelNode<StoryInteractable>("ShoreMirror");
        _crossing = LevelNode<StoryInteractable>("ShoreCrossing");
        _hintLectern = LevelNode<StoryInteractable>("OrinCoastHint");
        Rebind(_tideMarker, OnTideMarkerUsed);
        Rebind(_mirror, OnMirrorUsed);
        Rebind(_crossing, OnCrossingUsed);
        Rebind(_hintLectern, OnHintUsed);
        SetStoryEnabled(_tideMarker, false);
        SetStoryEnabled(_mirror, false);
        SetStoryEnabled(_crossing, false);
        SetStoryEnabled(_hintLectern, false);
        _verify = ChapterLaunch.IsChapter6VerifyRequested(OS.GetEnvironment);
        _verifyHint = ChapterLaunch.IsChapter6HintRequested(OS.GetEnvironment);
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
        var fromPosition = new Vector3(10f, 7f, 15f);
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
        SetStoryEnabled(_tideMarker, true);
        SetStoryEnabled(_mirror, true);
        SetStoryEnabled(_crossing, true);
        SetStoryEnabled(_hintLectern, true);
        Hud?.ShowFeedback(Chapter6StoryRules.ExploreText, 10f);
        GD.Print("The Unbinding: Chapter 6 coast control returns. The tide marker, shore mirror, crossing, and optional hint are ready.");
    }

    private void OnTideMarkerUsed(StoryInteractable _)
    {
        _tideMarker?.Rearm();
        if (_phase == Phase.Opening)
        {
            return;
        }

        if (_mechanism.ReadTideMarker())
        {
            if (_tideMarker != null)
            {
                _tideMarker.Prompt = "Review the tide marker";
                _tideMarker.Feedback = Chapter6StoryRules.TideMarkerFeedback;
            }

            Hud?.ShowFeedback(Chapter6StoryRules.TideMarkerFeedback, 10f);
            Hud?.ShowJournalNote("Chapter 6: The tide marker describes the safe waterline and the shore mirror’s three reflections.");
            GD.Print("The Unbinding: Chapter 6 tide marker read; the safe waterline is understood.");
            return;
        }

        Hud?.ShowFeedback(Chapter6StoryRules.TideMarkerFeedback, 8f);
    }

    private void OnMirrorUsed(StoryInteractable _)
    {
        _mirror?.Rearm();
        if (_phase == Phase.Opening)
        {
            return;
        }

        if (!_mechanism.TideMarkerRead)
        {
            Hud?.ShowFeedback(Chapter6StoryRules.MirrorNeedsMarkerFeedback, 8f);
            GD.Print("The Unbinding: Chapter 6 shore mirror waited for the tide marker; no progress changed.");
            return;
        }

        if (_mechanism.TurnMirror())
        {
            _level?.SetMirrorStage(_mechanism.MirrorTurns);
            var feedback = Chapter6StoryRules.MirrorFeedback(_mechanism.MirrorTurns);
            if (_mirror != null)
            {
                _mirror.Prompt = Chapter6StoryRules.MirrorPrompt(_mechanism.MirrorTurns);
                _mirror.Feedback = feedback;
            }

            Hud?.ShowFeedback(feedback, 8f);
            GD.Print($"The Unbinding: Chapter 6 shore mirror turn {_mechanism.MirrorTurns}/{Chapter6Mechanism.RequiredMirrorTurns}.");
            if (_mechanism.MirrorAligned)
            {
                Hud?.ShowJournalNote("Chapter 6: The shore mirror is aligned; its light traces a steady path across the inlet.");
                GD.Print("The Unbinding: Chapter 6 shore mirror aligned; the reflected crossing is ready to stabilize.");
            }

            return;
        }

        Hud?.ShowFeedback(Chapter6StoryRules.MirrorFeedback(_mechanism.MirrorTurns), 8f);
    }

    private void OnCrossingUsed(StoryInteractable _)
    {
        _crossing?.Rearm();
        if (_phase == Phase.Opening)
        {
            return;
        }

        if (!_mechanism.MirrorAligned)
        {
            Hud?.ShowFeedback(Chapter6StoryRules.CrossingNeedsMirrorFeedback, 8f);
            GD.Print("The Unbinding: Chapter 6 crossing waited for mirror alignment; no progress changed.");
            return;
        }

        if (_mechanism.StabilizeCrossing())
        {
            _phase = Phase.Complete;
            _level?.SetCrossingStabilized();
            if (_crossing != null)
            {
                _crossing.Prompt = "Listen to the stable shore crossing";
                _crossing.Feedback = Chapter6StoryRules.CompletionFeedback;
            }

            Hud?.ShowFeedback(Chapter6StoryRules.CompletionFeedback, 10f);
            Hud?.ShowJournalNote("Chapter 6: The reflected shore crossing is stable, and the coast keeps its own tide.");
            GD.Print("The Unbinding: Chapter 6 Mirror Coast milestone complete; the tide marker was read, mirror aligned, and crossing stabilized.");
            return;
        }

        Hud?.ShowFeedback(Chapter6StoryRules.CompletionFeedback, 8f);
    }

    private void OnHintUsed(StoryInteractable _)
    {
        _hintRead = true;
        _hintLectern?.Rearm();
        Hud?.ShowFeedback(Chapter6StoryRules.MechanismHint(_mechanism), 8f);
        GD.Print("The Unbinding: Orin offered an optional Mirror Coast hint. Mechanism progress is unchanged.");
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
            if (!_mechanism.TideMarkerRead)
            {
                InteractForVerify(_tideMarker);
                return;
            }

            if (!_mechanism.MirrorAligned)
            {
                InteractForVerify(_mirror);
                return;
            }

            if (!_mechanism.IsComplete)
            {
                InteractForVerify(_crossing);
                return;
            }
        }

        if (_phase == Phase.Complete)
        {
            FinishVerify();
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

    private void FinishVerify()
    {
        var ready = CrewReady && _mechanism.IsComplete && _mechanism.TideMarkerRead && _mechanism.MirrorAligned
            && (!_verifyHint || _hintRead) && _phase == Phase.Complete;
        GD.Print(ready
            ? $"The Unbinding: Chapter 6 verify finished after the tide marker, mirror alignment, safe crossing, and all companions. hint={_hintRead}."
            : $"The Unbinding: Chapter 6 verify finished with a missing beat. crew={CrewReady} marker={_mechanism.TideMarkerRead} mirror={_mechanism.MirrorTurns} crossing={_mechanism.IsComplete} hint={_hintRead}.");
        GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
    }
}