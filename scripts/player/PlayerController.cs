using Godot;
using TheUnbinding.Core;
using TheUnbinding.Ui;
using TheUnbinding.World;

namespace TheUnbinding.Player;

/// <summary>
/// Third-person CharacterBody3D with camera-relative movement, mouse and gamepad look,
/// toggle sprint, generous interaction, and forgiving fall recovery.
/// </summary>
public partial class PlayerController : CharacterBody3D
{
    [Export] public float WalkSpeed { get; set; } = 5.5f;
    [Export] public float SprintSpeed { get; set; } = 8.25f;
    [Export] public float JumpVelocity { get; set; } = 4.6f;
    [Export] public float MouseSensitivity { get; set; } = 0.0024f;
    [Export] public float GamepadLookSensitivity { get; set; } = 2.4f;
    [Export] public float MinPitchDegrees { get; set; } = -35f;
    [Export] public float MaxPitchDegrees { get; set; } = 50f;
    [Export] public float FallRecoveryY { get; set; } = -10f;
    [Export] public float InteractRange { get; set; } = 4.5f;
    [Export] public NodePath CameraPivotPath { get; set; } = "CameraPivot";
    [Export] public Vector3 RespawnPosition { get; set; } = new(0f, 1.1f, 8f);

    private Node3D _cameraPivot = null!;
    private Camera3D? _camera;
    private HudController? _hud;
    private GreyboxInteractable? _nearbyInteractable;
    private float _pitch;
    private bool _sprinting;
    private Vector3 _lastSafePosition;
    private bool _vaulting;
    private float _vaultElapsed;
    private Vector3 _vaultFrom;
    private Vector3 _vaultTo;
    private uint _vaultSavedLayer = 1;
    private uint _vaultSavedMask = 1;
    private bool _catwalkCamera;
    private float _swayTime;
    private Vector3 _cameraRestPosition = new(0.35f, 0.7f, 4.8f);
    private float _cameraRestFov = 70f;
    private float _gravity = 9.8f;
    private const float VaultSeconds = PlayerMotionMath.VaultSeconds;

    public bool IsSprinting => _sprinting;
    public bool StoryLocked { get; private set; }
    public bool IsVaulting => _vaulting;
    public GreyboxInteractable? NearbyInteractable => _nearbyInteractable;
    public Vector3 LastSafePosition => _lastSafePosition;

    public void SetStoryLocked(bool locked)
    {
        StoryLocked = locked;
        if (!locked)
        {
            return;
        }

        Velocity = Vector3.Zero;
        _sprinting = false;
        _nearbyInteractable = null;
        ResolveHud();
        _hud?.SetSprinting(false);
        _hud?.HideInteractPrompt();
    }

    public void SetMouseCaptured(bool captured)
    {
        Input.MouseMode = captured
            ? Input.MouseModeEnum.Captured
            : Input.MouseModeEnum.Visible;
    }

    public override void _Ready()
    {
        InputActions.EnsureDefaults();
        _gravity = (float)ProjectSettings.GetSetting("physics/3d/default_gravity");
        _cameraPivot = GetNode<Node3D>(CameraPivotPath);
        _camera = _cameraPivot.GetNodeOrNull<Camera3D>("Camera3D");
        if (_camera != null)
        {
            _cameraRestPosition = _camera.Position;
            _cameraRestFov = _camera.Fov;
        }

        Input.MouseMode = Input.MouseModeEnum.Captured;
        AddToGroup("player");
        _lastSafePosition = RespawnPosition;
        ResolveHud();
        _hud?.SetSprinting(_sprinting);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (StoryLocked)
        {
            return;
        }

        if (@event is InputEventMouseMotion motion && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            ApplyLook(-motion.Relative.X * MouseSensitivity, -motion.Relative.Y * MouseSensitivity);
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event.IsActionPressed("ui_cancel"))
        {
            Input.MouseMode = Input.MouseMode == Input.MouseModeEnum.Captured
                ? Input.MouseModeEnum.Visible
                : Input.MouseModeEnum.Captured;
            GetViewport().SetInputAsHandled();
            return;
        }

        if (@event is InputEventMouseButton { Pressed: true } && Input.MouseMode != Input.MouseModeEnum.Captured)
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        var dt = (float)delta;
        ResolveHud();

        var velocity = Velocity;

        if (StoryLocked)
        {
            Velocity = Vector3.Zero;
            RememberSafeGround();
            if (PlayerMotionMath.ShouldRecoverFromFall(GlobalPosition.Y, FallRecoveryY))
            {
                RecoverFromFall();
            }

            return;
        }

        if (!IsOnFloor())
        {
            velocity.Y -= _gravity * dt;
        }

        ApplyGamepadLook(dt);
        UpdateSprintToggle();
        UpdateInteraction();
        UpdateCatwalkCamera(dt);

        if (_vaulting)
        {
            UpdateVault(dt);
            RememberSafeGround();
            if (PlayerMotionMath.ShouldRecoverFromFall(GlobalPosition.Y, FallRecoveryY))
            {
                RecoverFromFall();
            }

            return;
        }

        TryBeginAutoVault();
        if (_vaulting)
        {
            UpdateVault(dt);
            return;
        }

        if (IsOnFloor() && Input.IsActionJustPressed("jump"))
        {
            velocity.Y = JumpVelocity;
        }

        var input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        var direction = (GlobalTransform.Basis * new Vector3(input.X, 0f, input.Y)).Normalized();
        var speed = PlayerMotionMath.Speed(_sprinting, WalkSpeed, SprintSpeed);

        if (direction != Vector3.Zero)
        {
            velocity.X = direction.X * speed;
            velocity.Z = direction.Z * speed;
        }
        else
        {
            velocity.X = Mathf.MoveToward(velocity.X, 0f, speed);
            velocity.Z = Mathf.MoveToward(velocity.Z, 0f, speed);
        }

        Velocity = velocity;
        MoveAndSlide();
        RememberSafeGround();

        if (PlayerMotionMath.ShouldRecoverFromFall(GlobalPosition.Y, FallRecoveryY))
        {
            RecoverFromFall();
        }
    }

    public void SetCatwalkCamera(bool enabled)
    {
        _catwalkCamera = enabled;
        if (_camera == null)
        {
            return;
        }

        if (enabled)
        {
            _camera.Fov = 76f;
            _camera.Position = new Vector3(0.42f, 0.82f, 6.15f);
        }
        else
        {
            _camera.Fov = _cameraRestFov;
            _camera.Position = _cameraRestPosition;
            _cameraPivot.Rotation = new Vector3(_pitch, 0f, 0f);
        }
    }

    public void RememberSafeGround()
    {
        if (!PlayerMotionMath.ShouldRememberSafeGround(IsOnFloor(), GlobalPosition.Y))
        {
            return;
        }

        _lastSafePosition = GlobalPosition;
    }

    public void PlaceAt(Vector3 position)
    {
        EndVault();
        GlobalPosition = position;
        Velocity = Vector3.Zero;
        _lastSafePosition = position;
    }

    private void ResolveHud()
    {
        _hud ??= GetTree().GetFirstNodeInGroup("hud") as HudController;
        _hud ??= GetNodeOrNull<HudController>("../Hud");
    }

    private void ApplyGamepadLook(float dt)
    {
        var look = Input.GetVector("look_left", "look_right", "look_up", "look_down");
        if (look.LengthSquared() < 0.0001f)
        {
            return;
        }

        ApplyLook(-look.X * GamepadLookSensitivity * dt, -look.Y * GamepadLookSensitivity * dt);
    }

    private void ApplyLook(float yawDelta, float pitchDelta)
    {
        RotateY(yawDelta);
        _pitch = PlayerMotionMath.ClampPitchRadians(_pitch + pitchDelta, MinPitchDegrees, MaxPitchDegrees);
        _cameraPivot.Rotation = new Vector3(_pitch, 0f, 0f);
    }

    private void UpdateSprintToggle()
    {
        if (!Input.IsActionJustPressed("sprint"))
        {
            return;
        }

        _sprinting = PlayerMotionMath.ToggleSprint(_sprinting);
        _hud?.SetSprinting(_sprinting);
        GD.Print(_sprinting
            ? "The Unbinding: sprint toggled on."
            : "The Unbinding: sprint toggled off.");
    }

    private void UpdateInteraction()
    {
        _nearbyInteractable = FindNearbyInteractable();
        if (_nearbyInteractable != null)
        {
            _hud?.ShowInteractPrompt(_nearbyInteractable.Prompt);
        }
        else
        {
            _hud?.HideInteractPrompt();
        }

        if (_nearbyInteractable != null && Input.IsActionJustPressed("interact"))
        {
            var feedback = _nearbyInteractable.Interact();
            _hud?.ShowFeedback(feedback);
        }
    }

    private GreyboxInteractable? FindNearbyInteractable()
    {
        GreyboxInteractable? nearest = null;
        var nearestDistance = float.MaxValue;

        foreach (var node in GetTree().GetNodesInGroup("interactable"))
        {
            if (node is not GreyboxInteractable interactable || !interactable.CanUse)
            {
                continue;
            }

            var range = Mathf.Max(InteractRange, interactable.InteractRange);
            var distance = GlobalPosition.DistanceTo(interactable.GlobalPosition);
            if (distance > range || distance >= nearestDistance)
            {
                continue;
            }

            nearest = interactable;
            nearestDistance = distance;
        }

        return nearest;
    }

    private void RecoverFromFall()
    {
        EndVault();
        GlobalPosition = _lastSafePosition.Y > FallRecoveryY ? _lastSafePosition : RespawnPosition;
        Velocity = Vector3.Zero;
        GD.Print("The Unbinding: recovered from a fall. Story mode keeps the path forgiving.");
    }

    private void UpdateCatwalkCamera(float dt)
    {
        if (!_catwalkCamera || _camera == null)
        {
            return;
        }

        _swayTime += dt;
        var sway = Mathf.Sin(_swayTime * 1.15f) * 0.035f;
        _cameraPivot.Rotation = new Vector3(_pitch, 0f, sway);
    }

    private void TryBeginAutoVault()
    {
        if (!IsOnFloor())
        {
            return;
        }

        var input = Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        if (input.Length() < 0.28f)
        {
            return;
        }

        var forward = (GlobalTransform.Basis * new Vector3(input.X, 0f, input.Y)).Normalized();
        if (TryVaultCrate(forward) || TryVaultGap(forward))
        {
            return;
        }
    }

    private bool TryVaultCrate(Vector3 forward)
    {
        var space = GetWorld3D().DirectSpaceState;
        var from = GlobalPosition + new Vector3(0f, 0.42f, 0f);
        var to = from + forward * 1.55f;
        var query = PhysicsRayQueryParameters3D.Create(from, to);
        query.Exclude = [GetRid()];
        var hit = space.IntersectRay(query);
        if (hit.Count == 0)
        {
            return false;
        }

        var collider = hit["collider"].AsGodotObject() as Node3D;
        if (collider == null || !collider.IsInGroup("vaultable"))
        {
            return false;
        }

        var land = collider.GlobalPosition + forward * 1.85f;
        land.Y = GlobalPosition.Y;
        if (!HasFloorNear(land))
        {
            land = collider.GlobalPosition + forward * 1.45f;
            land.Y = GlobalPosition.Y;
        }

        BeginVault(land);
        GD.Print("The Unbinding: auto-vaulted a low crate.");
        return true;
    }

    private bool TryVaultGap(Vector3 forward)
    {
        var ahead = GlobalPosition + forward * 0.85f;
        if (HasFloorNear(ahead))
        {
            return false;
        }

        for (var distance = 1.35f; distance <= 2.6f; distance += 0.25f)
        {
            var land = GlobalPosition + forward * distance;
            land.Y = GlobalPosition.Y;
            if (!HasFloorNear(land))
            {
                continue;
            }

            BeginVault(land);
            GD.Print("The Unbinding: auto-vaulted a small catwalk gap.");
            return true;
        }

        return false;
    }

    private bool HasFloorNear(Vector3 point)
    {
        var space = GetWorld3D().DirectSpaceState;
        var from = point + new Vector3(0f, 1.1f, 0f);
        var to = point + new Vector3(0f, -1.4f, 0f);
        var query = PhysicsRayQueryParameters3D.Create(from, to);
        query.Exclude = [GetRid()];
        var hit = space.IntersectRay(query);
        if (hit.Count == 0)
        {
            return false;
        }

        var collider = hit["collider"].AsGodotObject() as Node;
        return collider == null || !collider.IsInGroup("vaultable");
    }

    private void BeginVault(Vector3 land)
    {
        _vaulting = true;
        _vaultElapsed = 0f;
        _vaultFrom = GlobalPosition;
        _vaultTo = land;
        Velocity = Vector3.Zero;
        _vaultSavedLayer = CollisionLayer;
        _vaultSavedMask = CollisionMask;
        CollisionLayer = 0;
        CollisionMask = 0;
    }

    /// <summary>
    /// Stops any vault in progress and gives the body its collision back.
    /// Story teleports and fall recovery can cut a vault short, and without this
    /// the captain would keep zero collision and drop through every floor.
    /// </summary>
    private void EndVault()
    {
        if (!_vaulting)
        {
            return;
        }

        _vaulting = false;
        CollisionLayer = _vaultSavedLayer;
        CollisionMask = _vaultSavedMask;
    }

    private void UpdateVault(float dt)
    {
        _vaultElapsed += dt;
        var t = PlayerMotionMath.VaultProgress(_vaultElapsed, VaultSeconds);
        var eased = PlayerMotionMath.SmoothStep(t);
        var position = _vaultFrom.Lerp(_vaultTo, eased);
        position.Y += PlayerMotionMath.VaultHeightOffset(t);
        GlobalPosition = position;
        Velocity = Vector3.Zero;

        if (t < 1f)
        {
            return;
        }

        EndVault();
        GlobalPosition = _vaultTo;
        Velocity = Vector3.Zero;
        _lastSafePosition = _vaultTo;
    }
}
