using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 2 arrival: The Lantern at the Sunken Library dock, Bramble aboard,
/// optional lore plaques, and the walk to Orin.
/// </summary>
public partial class Chapter2ArrivalDirector : SceneDirector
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
    private StoryInteractable? _meetOrin;
    private StoryInteractable? _plaqueStacks;
    private StoryInteractable? _plaqueBeacon;
    private StoryInteractable? _plaqueWaystone;
    private float _openingElapsed;
    private bool _verify;
    private float _verifyWait;
    private bool _curiousExplorer;

    public bool ChoseCuriousExplorer => _curiousExplorer;

    protected override string LevelName => "SunkenLibraryLevel";

    public override void _Ready()
    {
        AddToGroup("chapter2_arrival");
        CallDeferred(nameof(BeginScene));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        TickConfirm(dt);
        RecoverIfInWater();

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
        var orin = FirstInGroup<CompanionFollower>("companion_orin");
        if (orin != null)
        {
            orin.FollowEnabled = false;
            orin.Visible = false;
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
            "The Lantern rests at the Sunken Library quay. The distress beacon is quiet now.",
            SkipHint);
        ArmConfirm();
        _verify = ChapterLaunch.IsChapter2VerifyRequested(OS.GetEnvironment);
        if (_verify)
        {
            _openingElapsed = OpeningSettleSeconds;
            _verifyWait = 0.35f;
            GD.Print("The Unbinding: Chapter 2 arrival verify mode on.");
        }

        GD.Print("The Unbinding: Chapter 2 begins on the Sunken Library arrival dock.");
    }

    private void BindWorld()
    {
        BindCast();
        _meetOrin = LevelNode<StoryInteractable>("MeetOrin");
        _plaqueStacks = LevelNode<StoryInteractable>("LorePlaqueStacks");
        _plaqueBeacon = LevelNode<StoryInteractable>("LorePlaqueBeacon");
        _plaqueWaystone = LevelNode<StoryInteractable>("LorePlaqueWaystone");

        Rebind(_meetOrin, OnMeetOrin);
        Rebind(_plaqueStacks, OnLorePlaque);
        Rebind(_plaqueBeacon, OnLorePlaque);
        Rebind(_plaqueWaystone, OnLorePlaque);
        EnableExploreInteractables(false);
    }

    private void StartOpeningCamera()
    {
        StartCutsceneCamera("LibraryOpeningCamera", 64f, new Vector3(8.4f, 6.2f, 12.6f), new Vector3(-2.4f, 1.4f, 5.2f));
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
            "Walk the quay and the flooded hall. Bramble follows. Speak with Orin when you reach the lectern.",
            8f);
        GD.Print("The Unbinding: Chapter 2 dock control returns. The archive hall is open.");
        if (_verify)
        {
            _verifyWait = 0.25f;
        }
    }

    private void EnableExploreInteractables(bool enabled)
    {
        SetStoryEnabled(_meetOrin, enabled);
        SetStoryEnabled(_plaqueStacks, enabled);
        SetStoryEnabled(_plaqueBeacon, enabled);
        SetStoryEnabled(_plaqueWaystone, enabled);
    }

    private void OnMeetOrin(StoryInteractable _)
    {
        if (_phase != Phase.Explore)
        {
            _meetOrin?.Rearm();
            return;
        }

        _phase = Phase.Complete;
        if (_meetOrin != null)
        {
            _meetOrin.StoryEnabled = false;
        }

        var orin = FirstInGroup<Chapter2OrinDirector>("chapter2_orin");
        orin?.BeginMeeting(_curiousExplorer);
        GD.Print("The Unbinding: the captain meets Orin at the archive lectern.");
    }

    private void OnLorePlaque(StoryInteractable plaque)
    {
        plaque.Rearm();
        var name = plaque.Name.ToString();
        var journal = Chapter2StoryRules.LorePlaqueJournal(name, _curiousExplorer);
        if (journal != null)
        {
            Hud?.ShowJournalNote(journal);
        }

        Hud?.ShowFeedback(Chapter2StoryRules.LorePlaqueFeedback(name, _curiousExplorer), 8f);
        GD.Print($"The Unbinding: lore plaque read ({name}). Progress stays open.");
    }

    public void MarkCuriousExplorer(bool curious)
    {
        _curiousExplorer = curious;
    }

    private void RecoverIfInWater()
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
        Companion?.SnapToTarget();
        GD.Print("The Unbinding: recovered the captain from the library water. Story mode stays forgiving.");
    }

    private void UpdateVerify(float dt)
    {
        if (_phase == Phase.Opening)
        {
            FinishOpening();
            return;
        }

        if (_phase != Phase.Explore || Captain == null || _meetOrin == null)
        {
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        Captain.PlaceAt(_meetOrin.GlobalPosition + new Vector3(0f, 0.12f, 1.1f));
        Companion?.SnapToTarget();
        OnMeetOrin(_meetOrin);
    }
}
