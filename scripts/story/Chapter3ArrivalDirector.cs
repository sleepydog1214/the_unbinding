using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 3 arrival: The Lantern at the Twilight Bazaar dock, Bramble and Orin aboard,
/// optional lore plaques, and the walk to Vesper.
/// </summary>
public partial class Chapter3ArrivalDirector : SceneDirector
{
    private enum Phase
    {
        Opening,
        Explore,
        Complete
    }

    private const float OpeningSettleSeconds = 3.6f;
    private static readonly Vector3 DockSpawn = new(0f, 0.12f, 8.1f);

    private Phase _phase = Phase.Opening;
    private CompanionFollower? _orin;
    private StoryInteractable? _meetVesper;
    private StoryInteractable? _plaqueStalls;
    private StoryInteractable? _plaqueWatch;
    private StoryInteractable? _plaqueArch;
    private float _openingElapsed;
    private bool _verify;
    private float _verifyWait;
    private bool _curiousExplorer;

    public bool ChoseCuriousExplorer => _curiousExplorer;

    protected override string LevelName => "TwilightBazaarLevel";

    public override void _Ready()
    {
        AddToGroup("chapter3_arrival");
        CallDeferred(nameof(BeginScene));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        TickConfirm(dt);
        RecoverIfOffWalkway();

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
        Companion?.BecomeBramble();
        _orin?.BecomeOrin();
        if (_orin != null)
        {
            _orin.FollowEnabled = true;
            _orin.Visible = true;
            _orin.SnapToTarget();
        }

        var vesper = FirstInGroup<CompanionFollower>("companion_vesper");
        if (vesper != null)
        {
            vesper.FollowEnabled = false;
            vesper.Visible = false;
        }

        if (Captain != null)
        {
            Captain.RespawnPosition = DockSpawn;
            Captain.PlaceAt(DockSpawn);
            Captain.SetStoryLocked(true);
        }

        Companion?.SnapToTarget();
        StartOpeningCamera();
        Hud?.ShowOpeningBeat(
            "The Lantern rests at the Twilight Bazaar dock. Lanterns light the market lane.",
            SkipHint);
        ArmConfirm();
        _verify = ChapterLaunch.IsChapter3VerifyRequested(OS.GetEnvironment);
        if (_verify)
        {
            _openingElapsed = OpeningSettleSeconds;
            _verifyWait = 0.35f;
            GD.Print("The Unbinding: Chapter 3 arrival verify mode on.");
        }

        GD.Print("The Unbinding: Chapter 3 begins on the Twilight Bazaar arrival dock.");
    }

    private void BindWorld()
    {
        BindCast();
        _orin = FirstInGroup<CompanionFollower>("companion_orin");
        _meetVesper = LevelNode<StoryInteractable>("MeetVesper");
        _plaqueStalls = LevelNode<StoryInteractable>("LorePlaqueStalls");
        _plaqueWatch = LevelNode<StoryInteractable>("LorePlaqueWatch");
        _plaqueArch = LevelNode<StoryInteractable>("LorePlaqueArch");

        Rebind(_meetVesper, OnMeetVesper);
        Rebind(_plaqueStalls, OnLorePlaque);
        Rebind(_plaqueWatch, OnLorePlaque);
        Rebind(_plaqueArch, OnLorePlaque);
        EnableExploreInteractables(false);
    }

    private void StartOpeningCamera()
    {
        StartCutsceneCamera("BazaarOpeningCamera", 64f, new Vector3(8.4f, 6.2f, 12.6f), new Vector3(-2.4f, 1.4f, 5.2f));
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
        var fromPos = new Vector3(8.4f, 6.2f, 12.6f);
        var toPos = CaptainCamera.GlobalPosition;
        CutsceneCamera.GlobalPosition = fromPos.Lerp(toPos, t);
        var lookFrom = new Vector3(-2.4f, 1.4f, 5.2f);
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
        EnableExploreInteractables(true);
        Hud?.ShowFeedback(
            "Walk the dock and the lantern-lit stalls. Bramble and Orin follow. Speak with Vesper when you reach the stall.",
            8f);
        GD.Print("The Unbinding: Chapter 3 dock control returns. The bazaar walkways are open.");
        if (_verify)
        {
            _verifyWait = 0.25f;
        }
    }

    private void EnableExploreInteractables(bool enabled)
    {
        SetStoryEnabled(_meetVesper, enabled);
        SetStoryEnabled(_plaqueStalls, enabled);
        SetStoryEnabled(_plaqueWatch, enabled);
        SetStoryEnabled(_plaqueArch, enabled);
    }

    private void OnMeetVesper(StoryInteractable _)
    {
        if (_phase != Phase.Explore)
        {
            _meetVesper?.Rearm();
            return;
        }

        _phase = Phase.Complete;
        if (_meetVesper != null)
        {
            _meetVesper.StoryEnabled = false;
        }

        var vesper = FirstInGroup<Chapter3VesperDirector>("chapter3_vesper");
        vesper?.BeginMeeting(_curiousExplorer);
        GD.Print("The Unbinding: the captain meets Vesper at the bazaar stall.");
    }

    private void OnLorePlaque(StoryInteractable plaque)
    {
        plaque.Rearm();
        var name = plaque.Name.ToString();
        var journal = Chapter3StoryRules.LorePlaqueJournal(name, _curiousExplorer);
        if (journal != null)
        {
            Hud?.ShowJournalNote(journal);
        }

        Hud?.ShowFeedback(Chapter3StoryRules.LorePlaqueFeedback(name, _curiousExplorer), 8f);
        GD.Print($"The Unbinding: lore plaque read ({name}). Progress stays open.");
    }

    public void MarkCuriousExplorer(bool curious)
    {
        _curiousExplorer = curious;
    }

    private void RecoverIfOffWalkway()
    {
        if (Captain == null)
        {
            return;
        }

        if (Captain.GlobalPosition.Y >= -0.55f)
        {
            return;
        }

        var safe = Captain.LastSafePosition.Y > -0.4f ? Captain.LastSafePosition : DockSpawn;
        Captain.PlaceAt(safe);
        SnapCrew();
        GD.Print("The Unbinding: recovered the captain from the bazaar drop. Story mode stays forgiving.");
    }

    private void SnapCrew()
    {
        Companion?.SnapToTarget();
        _orin?.SnapToTarget();
        var vesper = FirstInGroup<CompanionFollower>("companion_vesper");
        if (vesper is { FollowEnabled: true })
        {
            vesper.SnapToTarget();
        }
    }

    private void UpdateVerify(float dt)
    {
        if (_phase == Phase.Opening)
        {
            FinishOpening();
            return;
        }

        if (_phase != Phase.Explore || Captain == null || _meetVesper == null)
        {
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        Captain.PlaceAt(_meetVesper.GlobalPosition + new Vector3(0f, 0.12f, 1.1f));
        SnapCrew();
        OnMeetVesper(_meetVesper);
    }
}
