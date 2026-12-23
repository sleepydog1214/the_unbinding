using System;
using Godot;
using TheUnbinding.Companions;
using TheUnbinding.Core;
using TheUnbinding.Player;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Story;

/// <summary>
/// Chapter 2 arrival: The Lantern at the Sunken Library dock, Bramble aboard,
/// optional lore plaques, and the walk to Orin.
/// </summary>
public partial class Chapter2ArrivalDirector : Node3D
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
    private Camera3D? _playerCamera;
    private Camera3D? _openingCamera;
    private StoryInteractable? _meetOrin;
    private StoryInteractable? _plaqueStacks;
    private StoryInteractable? _plaqueBeacon;
    private StoryInteractable? _plaqueWaystone;
    private readonly ConfirmGate _confirmGate = new();
    private float _openingElapsed;
    private bool _verify;
    private float _verifyWait;
    private bool _curiousExplorer;

    public bool ChoseCuriousExplorer => _curiousExplorer;

    public override void _Ready()
    {
        AddToGroup("chapter2_arrival");
        CallDeferred(nameof(BeginScene));
    }

    public override void _Process(double delta)
    {
        var dt = (float)delta;
        _confirmGate.Tick(dt);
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
        _bramble?.BecomeBramble();
        var orin = GetTree().GetFirstNodeInGroup("companion_orin") as CompanionFollower;
        if (orin != null)
        {
            orin.FollowEnabled = false;
            orin.Visible = false;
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
            "The Lantern rests at the Sunken Library quay. The distress beacon is quiet now.",
            "Space  /  Click  /  A     Skip");
        ArmConfirmGate();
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
        _player = GetTree().GetFirstNodeInGroup("player") as PlayerController;
        _hud = GetTree().GetFirstNodeInGroup("hud") as HudController;
        _bramble = GetTree().GetFirstNodeInGroup("companion") as CompanionFollower;
        _playerCamera = _player?.GetNodeOrNull<Camera3D>("CameraPivot/Camera3D");
        _meetOrin = GetNodeOrNull<StoryInteractable>("../SunkenLibraryLevel/MeetOrin");
        _plaqueStacks = GetNodeOrNull<StoryInteractable>("../SunkenLibraryLevel/LorePlaqueStacks");
        _plaqueBeacon = GetNodeOrNull<StoryInteractable>("../SunkenLibraryLevel/LorePlaqueBeacon");
        _plaqueWaystone = GetNodeOrNull<StoryInteractable>("../SunkenLibraryLevel/LorePlaqueWaystone");

        BindRepeatable(_meetOrin, OnMeetOrin);
        BindRepeatable(_plaqueStacks, OnLorePlaque);
        BindRepeatable(_plaqueBeacon, OnLorePlaque);
        BindRepeatable(_plaqueWaystone, OnLorePlaque);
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
            Name = "LibraryOpeningCamera",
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
        SetStory(_meetOrin, enabled);
        SetStory(_plaqueStacks, enabled);
        SetStory(_plaqueBeacon, enabled);
        SetStory(_plaqueWaystone, enabled);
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

        var orin = GetTree().GetFirstNodeInGroup("chapter2_orin") as Chapter2OrinDirector;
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
            _hud?.ShowJournalNote(journal);
        }

        _hud?.ShowFeedback(Chapter2StoryRules.LorePlaqueFeedback(name, _curiousExplorer), 8f);
        GD.Print($"The Unbinding: lore plaque read ({name}). Progress stays open.");
    }

    public void MarkCuriousExplorer(bool curious)
    {
        _curiousExplorer = curious;
    }

    private void RecoverIfInWater()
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
        _bramble?.SnapToTarget();
        GD.Print("The Unbinding: recovered the captain from the library water. Story mode stays forgiving.");
    }

    private void UpdateVerify(float dt)
    {
        if (_phase == Phase.Opening)
        {
            FinishOpening();
            return;
        }

        if (_phase != Phase.Explore || _player == null || _meetOrin == null)
        {
            return;
        }

        _verifyWait -= dt;
        if (_verifyWait > 0f)
        {
            return;
        }

        _player.PlaceAt(_meetOrin.GlobalPosition + new Vector3(0f, 0.12f, 1.1f));
        _bramble?.SnapToTarget();
        OnMeetOrin(_meetOrin);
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
