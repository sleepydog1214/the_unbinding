using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 4 arrival and the first Glass Garden mechanism milestone.
/// </summary>
public partial class Chapter4Director : SceneDirector
{
    private enum Phase
    {
        Opening,
        Explore,
        Complete
    }

    private const float OpeningSettleSeconds = 3.2f;
    private static readonly Vector3 GardenSpawn = new(0f, 0.12f, 8.1f);

    private readonly Chapter4Mechanism _mechanism = new();
    private Phase _phase = Phase.Opening;
    private CompanionFollower? _orin;
    private CompanionFollower? _vesper;
    private StoryInteractable? _heart;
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

    public int MechanismProgress => _mechanism.Progress;
    public bool MilestoneComplete => _phase == Phase.Complete && _mechanism.IsComplete;
    public bool CrewReady => Companion?.CompanionName == "Bramble"
        && _orin?.CompanionName == "Orin"
        && _vesper?.CompanionName == "Vesper";

    protected override string LevelName => "GlassGardenLevel";

    public override void _Ready()
    {
        AddToGroup("chapter4_story");
        CallDeferred(nameof(BeginScene));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        TickConfirm(dt);
        FlushPendingFeedback();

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
            Captain.RespawnPosition = GardenSpawn;
            Captain.PlaceAt(GardenSpawn);
            Captain.SetStoryLocked(true);
        }

        SnapCrew();
        StartCutsceneCamera("GardenOpeningCamera", 62f, new Vector3(8.8f, 6.8f, 14f), new Vector3(0f, 1.7f, -5f));
        Hud?.ShowOpeningBeat(Chapter4StoryRules.ArrivalText, SkipHint);
        ArmConfirm();
        _verify = ChapterLaunch.IsChapter4VerifyRequested(OS.GetEnvironment);
        _verifyHint = ChapterLaunch.IsChapter4HintRequested(OS.GetEnvironment);
        _handoffVerify = ChapterLaunch.IsChapter4ToChapter5VerifyRequested(OS.GetEnvironment);
        if (_verify)
        {
            _openingElapsed = OpeningSettleSeconds;
            _verifyWait = 0.35f;
            GD.Print("The Unbinding: Chapter 4 arrival verify mode on.");
        }

        GD.Print("The Unbinding: Chapter 4 begins in the Glass Garden. Bramble, Orin, and Vesper arrive with the captain.");
    }

    private void BindWorld()
    {
        BindCast();
        _orin = FirstInGroup<CompanionFollower>("companion_orin");
        _vesper = FirstInGroup<CompanionFollower>("companion_vesper");
        _heart = LevelNode<StoryInteractable>("GardenHeart");
        _hintLectern = LevelNode<StoryInteractable>("OrinHintLectern");
        _heading = LevelNode<StoryInteractable>("FoundryHeading");
        Rebind(_heart, OnHeartUsed);
        Rebind(_hintLectern, OnHintUsed);
        Rebind(_heading, OnHeadingUsed);
        SetStoryEnabled(_heart, false);
        SetStoryEnabled(_hintLectern, false);
        SetStoryEnabled(_heading, false);
        _verify = ChapterLaunch.IsChapter4VerifyRequested(OS.GetEnvironment);
        _verifyHint = ChapterLaunch.IsChapter4HintRequested(OS.GetEnvironment);
        _handoffVerify = ChapterLaunch.IsChapter4ToChapter5VerifyRequested(OS.GetEnvironment);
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
        var fromPosition = new Vector3(8.8f, 6.8f, 14f);
        CutsceneCamera.GlobalPosition = fromPosition.Lerp(CaptainCamera.GlobalPosition, t);
        var lookFrom = new Vector3(0f, 1.7f, -5f);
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
        SetStoryEnabled(_heart, true);
        SetStoryEnabled(_hintLectern, true);
        QueueFeedback(Chapter4StoryRules.ExploreText, 9f);
        GD.Print("The Unbinding: Chapter 4 garden control returns. The heart and optional hint are ready.");
    }

    private void OnHeartUsed(StoryInteractable _)
    {
        if (_phase == Phase.Opening)
        {
            _heart?.Rearm();
            return;
        }

        if (_phase == Phase.Complete)
        {
            _heart?.Rearm();
            QueueFeedback(Chapter4StoryRules.CompletionFeedback, 8f);
            return;
        }

        if (!_mechanism.Advance())
        {
            return;
        }

        if (_heart != null)
        {
            _heart.Prompt = Chapter4StoryRules.MechanismPrompt(_mechanism.Progress);
            _heart.Feedback = Chapter4StoryRules.MechanismFeedback(_mechanism.Progress);
            _heart.Rearm();
        }

        QueueFeedback(Chapter4StoryRules.MechanismFeedback(_mechanism.Progress), 8f);
        GD.Print($"The Unbinding: Glass Garden heart pulse {_mechanism.Progress}/{Chapter4Mechanism.RequiredBeats}.");
        if (_mechanism.IsComplete)
        {
            _phase = Phase.Complete;
            SetStoryEnabled(_heading, true);
            Hud?.ShowJournalNote("Chapter 4: The Glass Garden heart is awake. Its quiet mechanism rests in harmony.");
            GD.Print("The Unbinding: Chapter 4 Glass Garden heart awakened; Bramble, Orin, and Vesper are together.");
        }
    }

    private void OnHintUsed(StoryInteractable _)
    {
        _hintRead = true;
        _hintLectern?.Rearm();
        QueueFeedback(Chapter4StoryRules.MechanismHint(_mechanism.Progress), 8f);
        GD.Print("The Unbinding: Orin offered an optional Glass Garden hint. Mechanism progress is unchanged.");
    }

    private void OnHeadingUsed(StoryInteractable _)
    {
        if (!Chapter4StoryRules.CanReadChapter5Heading(_mechanism.IsComplete))
        {
            _heading?.Rearm();
            return;
        }

        if (!_headingRead)
        {
            _headingRead = true;
            if (_heading != null)
            {
                _heading.Prompt = Chapter4StoryRules.HeadingPrompt(true);
                _heading.Feedback = string.Join(" ", Chapter4StoryRules.Chapter5HeadingLines());
                _heading.Rearm();
            }

            QueueFeedback(string.Join(" ", Chapter4StoryRules.Chapter5HeadingLines()), 12f);
            Hud?.ShowJournalNote("Heading read: the Clockwork Foundry. The old network’s cost waits to be understood.");
            GD.Print("The Unbinding: Chapter 4 Clockwork Foundry heading read. It can be locked with a second interaction.");
            return;
        }

        _headingLocked = Chapter4StoryRules.HeadingLocksOnUse(_headingRead);
        _heading?.Rearm();
        var staysInChapter4 = _verify && !_handoffVerify;
        if (Chapter4StoryRules.ShouldEnterChapter5AfterHeading(_headingLocked, staysInChapter4))
        {
            GD.Print("The Unbinding: leaving the Glass Garden for Chapter 5, the Clockwork Foundry.");
            GetTree().ChangeSceneToFile(ChapterLaunch.Chapter5ScenePath);
            return;
        }

        QueueFeedback("The Clockwork Foundry heading is locked. The Glass Garden milestone remains here.", 8f);
        GD.Print("The Unbinding: Chapter 4 verify kept the Clockwork Foundry heading at the Glass Garden boundary.");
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
            _hintLectern?.Interact();
            return;
        }

        if (_phase == Phase.Explore && _heart != null)
        {
            Captain?.PlaceAt(_heart.GlobalPosition + new Vector3(0f, 0.12f, 1.7f));
            SnapCrew();
            _heart.Interact();
            return;
        }

        if (_phase == Phase.Complete)
        {
            if (!_handoffVerify)
            {
                _heart?.Interact();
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

            if (_heading != null)
            {
                Captain?.PlaceAt(_heading.GlobalPosition + new Vector3(0f, 0.12f, 1.8f));
                SnapCrew();
                _heading.Interact();
            }
        }
    }

    private bool FinishVerify(bool handoff = false)
    {
        var hintOk = !_verifyHint || _hintRead;
        var ready = CrewReady && _mechanism.IsComplete && hintOk && _phase == Phase.Complete;
        GD.Print(ready
            ? $"The Unbinding: Chapter 4 verify finished after the Glass Garden heart and all companions. hint={_hintRead} pulses={_mechanism.Progress}."
            : $"The Unbinding: Chapter 4 verify finished with a missing beat. crew={CrewReady} hint={_hintRead} pulses={_mechanism.Progress}.");
        if (!ready || !handoff)
        {
            GetTree().Quit(ready ? VerifyOptions.SuccessExitCode : VerifyOptions.MissingBeatExitCode);
        }

        return ready;
    }
}