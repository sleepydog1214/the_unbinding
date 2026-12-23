using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 3 arrival: The Lantern at the Twilight Bazaar dock, Bramble and Orin aboard,
/// optional lore plaques, and the walk to Vesper.
/// </summary>
public partial class Chapter3ArrivalDirector : Node3D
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
    private PlayerController? _player;
    private HudController? _hud;
    private CompanionFollower? _bramble;
    private CompanionFollower? _orin;
    private Camera3D? _playerCamera;
    private Camera3D? _openingCamera;
    private StoryInteractable? _meetVesper;
    private StoryInteractable? _plaqueStalls;
    private StoryInteractable? _plaqueWatch;
    private StoryInteractable? _plaqueArch;
    private readonly ConfirmGate _confirmGate = new();
    private float _openingElapsed;
    private bool _verify;
    private float _verifyWait;
    private bool _curiousExplorer;

    public bool ChoseCuriousExplorer => _curiousExplorer;

    public override void _Ready()
    {
        AddToGroup("chapter3_arrival");
        CallDeferred(nameof(BeginScene));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        _confirmGate.Tick(dt);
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
        _bramble?.BecomeBramble();
        _orin?.BecomeOrin();
        if (_orin != null)
        {
            _orin.FollowEnabled = true;
            _orin.Visible = true;
            _orin.SnapToTarget();
        }

        var vesper = GetTree().GetFirstNodeInGroup("companion_vesper") as CompanionFollower;
        if (vesper != null)
        {
            vesper.FollowEnabled = false;
            vesper.Visible = false;
        }

        if (_player != null)
        {
            _player.RespawnPosition = DockSpawn;
            _player.PlaceAt(DockSpawn);
            _player.SetStoryLocked(true);
        }

        _bramble?.SnapToTarget();
        EnableExploreInteractables(false);
        StartOpeningCamera();
        _hud?.ShowOpeningBeat(
            "The Lantern rests at the Twilight Bazaar dock. Lanterns light the market lane.",
            "Space  /  Click  /  A     Skip");
        ArmConfirmGate();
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
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        _bramble = GetTree().GetFirstNodeInGroup("companion") as CompanionFollower;
        _orin = GetTree().GetFirstNodeInGroup("companion_orin") as CompanionFollower;
        _playerCamera = _player?.GetNodeOrNull<Camera3D>("CameraPivot/Camera3D");
        _meetVesper = GetNodeOrNull<StoryInteractable>("../TwilightBazaarLevel/MeetVesper");
        _plaqueStalls = GetNodeOrNull<StoryInteractable>("../TwilightBazaarLevel/LorePlaqueStalls");
        _plaqueWatch = GetNodeOrNull<StoryInteractable>("../TwilightBazaarLevel/LorePlaqueWatch");
        _plaqueArch = GetNodeOrNull<StoryInteractable>("../TwilightBazaarLevel/LorePlaqueArch");

        BindRepeatable(_meetVesper, OnMeetVesper);
        BindRepeatable(_plaqueStalls, OnLorePlaque);
        BindRepeatable(_plaqueWatch, OnLorePlaque);
        BindRepeatable(_plaqueArch, OnLorePlaque);
    }

    private void BindRepeatable(StoryInteractable? interactable, System.Action<StoryInteractable> handler)
    {
        if (interactable == null)
        {
            return;
        }

        interactable.Activated -= handler;
        interactable.Activated += handler;
        interactable.StoryEnabled = false;
    }

    private void StartOpeningCamera()
    {
        _openingCamera = new Camera3D
        {
            Name = "BazaarOpeningCamera",
            Fov = 64f,
            Current = true
        };
        AddChild(_openingCamera);
        _openingCamera.GlobalPosition = new Vector3(8.4f, 6.2f, 12.6f);
        _openingCamera.LookAt(new Vector3(-2.4f, 1.4f, 5.2f), Vector3.Up);
        if (_playerCamera != null)
        {
            _playerCamera.Current = false;
        }
    }

    private void UpdateOpening(float dt)
    {
        if (_openingCamera == null || _playerCamera == null)
        {
            FinishOpening();
            return;
        }

        _openingElapsed += dt;
        var t = Mathf.Clamp(_openingElapsed / OpeningSettleSeconds, 0f, 1f);
        t = t * t * (3f - 2f * t);
        var fromPos = new Vector3(8.4f, 6.2f, 12.6f);
        var toPos = _playerCamera.GlobalPosition;
        _openingCamera.GlobalPosition = fromPos.Lerp(toPos, t);
        var lookFrom = new Vector3(-2.4f, 1.4f, 5.2f);
        var lookTo = _player?.GlobalPosition + new Vector3(0f, 1.4f, -2.4f) ?? lookFrom;
        _openingCamera.LookAt(lookFrom.Lerp(lookTo, t), Vector3.Up);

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

        if (_openingCamera != null)
        {
            _openingCamera.Current = false;
            _openingCamera.QueueFree();
            _openingCamera = null;
        }

        if (_playerCamera != null)
        {
            _playerCamera.Current = true;
        }

        _hud?.HideOpeningBeat();
        _player?.SetStoryLocked(false);
        _player?.SetMouseCaptured(true);
        _phase = Phase.Explore;
        EnableExploreInteractables(true);
        _hud?.ShowFeedback(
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
        SetStory(_meetVesper, enabled);
        SetStory(_plaqueStalls, enabled);
        SetStory(_plaqueWatch, enabled);
        SetStory(_plaqueArch, enabled);
    }

    private static void SetStory(StoryInteractable? interactable, bool enabled)
    {
        if (interactable == null)
        {
            return;
        }

        interactable.StoryEnabled = enabled;
        if (enabled)
        {
            interactable.Rearm();
        }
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

        var vesper = GetTree().GetFirstNodeInGroup("chapter3_vesper") as Chapter3VesperDirector;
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
            _hud?.ShowJournalNote(journal);
        }

        _hud?.ShowFeedback(Chapter3StoryRules.LorePlaqueFeedback(name, _curiousExplorer), 8f);
        GD.Print($"The Unbinding: lore plaque read ({name}). Progress stays open.");
    }

    public void MarkCuriousExplorer(bool curious)
    {
        _curiousExplorer = curious;
    }

    private void RecoverIfOffWalkway()
    {
        if (_player == null)
        {
            return;
        }

        if (_player.GlobalPosition.Y >= -0.55f)
        {
            return;
        }

        var safe = _player.LastSafePosition.Y > -0.4f ? _player.LastSafePosition : DockSpawn;
        _player.PlaceAt(safe);
        SnapCrew();
        GD.Print("The Unbinding: recovered the captain from the bazaar drop. Story mode stays forgiving.");
    }

    private void SnapCrew()
    {
        _bramble?.SnapToTarget();
        _orin?.SnapToTarget();
        var vesper = GetTree().GetFirstNodeInGroup("companion_vesper") as CompanionFollower;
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

        if (_phase != Phase.Explore || _player == null || _meetVesper == null)
        {
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        _player.PlaceAt(_meetVesper.GlobalPosition + new Vector3(0f, 0.12f, 1.1f));
        SnapCrew();
        OnMeetVesper(_meetVesper);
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
